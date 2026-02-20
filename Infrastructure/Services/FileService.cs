using Application.DTOs.FileDto;
using Application.Interfaces;
using Application.Repositories;
using Application.Services;
using Application.Storage;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly IFileRepository _fileRepo;
        private readonly IFileStorage _fileStorage;
        private readonly IFileShareRepository _fileShareRepo;
        public FileService(IFileRepository fileRepo, IFileStorage fileStorage,
            IFileShareRepository fileShareRepo)
        {
            _fileRepo = fileRepo;
            _fileStorage = fileStorage;
            _fileShareRepo = fileShareRepo;
        }

        public async Task<bool> DeleteFileAsync(Guid fileId, Guid ownerId, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(fileId, ct);
            if (file is null)
                return false;
            if (file.OwnerUserId != ownerId)
                throw new UnauthorizedAccessException("You do not have permission to delete this file.");
            await _fileStorage.DeleteAsync(file.StoragePath, ct);
            _fileRepo.Remove(file);
            await _fileRepo.SaveChangesAsync(ct);
            return true;
        }

        public async Task<DownloadFileResponse?> DownloadAsync
            (Guid fileId, Guid RequstedUserId, string? email, bool isAuthencaticated, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(fileId, ct);
            if (file is null)
                return null;
            switch (file.AccessPolicy)
            {
                case AccessPolicy.Private:
                    if (file.OwnerUserId != RequstedUserId)
                        throw new UnauthorizedAccessException("You do not have permission to access this file.");
                    break;
                case AccessPolicy.Shared:
                    if (!isAuthencaticated)
                        throw new UnauthorizedAccessException("You do not have permission to access this file.");
                    if (file.OwnerUserId == RequstedUserId)
                        break;
                    var isAccess = await _fileShareRepo.IsSharedAsync(fileId, email ?? "", ct);
                    if (!(bool)isAccess)
                        throw new UnauthorizedAccessException("You do not have permission to access this file.");
                    break;
            }
            var content = await _fileStorage.OpenReadAsync(file.StoragePath, ct);
            return new DownloadFileResponse
            {
                Content = content,
                FileName = file.OriginalName,
                MimeType = file.MimeType
            };
        }

        public async Task<List<FileItemResponse>> GetByOwnerIdAsync(Guid ownerId, Guid? folderId, CancellationToken ct)
        {
            return await _fileRepo.GetByOwnerAsync(ownerId, folderId, ct)
                .Select(f => f.ToFileItemResponse()).ToListAsync();
        }

        public async Task<bool?> ShareFileAsync(Guid fileId, Guid ownerId, string email, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(fileId, ct);
            if (file is null)
                return null;
            if (file.OwnerUserId != ownerId)
                throw new UnauthorizedAccessException("You do not have permission to share this file.");
            await _fileShareRepo.AddAsync(new FileItemShare
            {
                FileId = fileId,
                SharedWithEmail = email,
                SharedAt = DateTime.UtcNow
            }, ct);
            await _fileShareRepo.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool?> UpdateAccessPolicyAsync(Guid fileId, Guid ownerId, AccessPolicy accessPolicy, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(fileId, ct);
            if (file is null)
                return null;
            if (file.OwnerUserId != ownerId)
                throw new UnauthorizedAccessException("You do not have permission to update this file.");
            file.AccessPolicy = accessPolicy;
            await _fileRepo.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool?> UpdateFolderAsync(Guid fileId, Guid ownerId, Guid folderId, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(fileId, ct);
            if (file is null)
                return null;
            if (file.OwnerUserId != ownerId)
                throw new UnauthorizedAccessException("You do not have permission to move this file.");
            file.FolderId = folderId;
            await _fileRepo.SaveChangesAsync(ct);
            return true;
        }

        public async Task<FileItemResponse> UploadFileAsync(Guid ownerId, Stream content, string originalName, string mimeType, long sizeBytes, CancellationToken ct)
        {
            var stored = _fileStorage.SaveAsync(content, originalName, ct);
            var entity = new FileItem
            {
                OwnerUserId = ownerId,
                OriginalName = originalName,
                StoredName = stored.Result.StoredName,
                MimeType = mimeType,
                SizeInBytes = sizeBytes,
                StoragePath = stored.Result.RelativePath,
                CreatedAt = DateTime.UtcNow,
                AccessPolicy = AccessPolicy.Private
            };
            await _fileRepo.AddAsync(entity, ct);
            await _fileRepo.SaveChangesAsync(ct);
            return entity.ToFileItemResponse();
        }
    }
}
