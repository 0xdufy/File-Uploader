using Application.DTOs.Folder;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Infrastructure.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class FolderService : IFolderService
    {
        private readonly IFolderRepository _folderRepo;
        public FolderService(IFolderRepository folderRepo)
        {
            _folderRepo = folderRepo;
        }
        public async Task<FolderResponse> CreateFolderAsync(Guid ownerId, string folderName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentException("Folder name cannot be empty.", nameof(folderName));
            var folder = new Folder
            {
                Id = Guid.NewGuid(),
                OwnerUserId = ownerId,
                Name = folderName,
                CreatedAt = DateTime.UtcNow
            };
            await _folderRepo.AddAsync(folder, ct);
            await _folderRepo.SaveChangesAsync(ct);
            return folder.ToFolderResponse();
        }

        public async Task<bool> DeleteFolderAsync(Guid folderId, Guid ownerId, CancellationToken ct)
        {
            var folder = await _folderRepo.GetByIdAsync(folderId, ct);
            if (folder is null)
                return false;
            if (folder.OwnerUserId != ownerId)
                throw new UnauthorizedAccessException("You do not have permission to delete this folder.");
            _folderRepo.Delete(folder);
            await _folderRepo.SaveChangesAsync(ct);
            return true;
        }

        public async Task<List<FolderResponse>> GetFoldersByOwnerAsync(Guid ownerId, CancellationToken ct)
            => await _folderRepo.ListByOwnerAsync(ownerId, ct)
                .ContinueWith(t => t.Result.Select(f => f.ToFolderResponse()).ToList(), ct);

        public async Task<FolderResponse?> RenameAsync(Guid folderId, Guid ownerId, string newFolderName, CancellationToken ct)
        {
            var folder = await _folderRepo.GetByIdAsync(folderId, ct);
            if(folder is null)
                return null;
            if (folder.OwnerUserId != ownerId)
                throw new UnauthorizedAccessException("You do not have permission to rename this folder.");
            if (string.IsNullOrWhiteSpace(newFolderName))
                throw new ArgumentException("Folder name cannot be empty.", nameof(newFolderName));
            folder.Name = newFolderName.Trim();
            await _folderRepo.SaveChangesAsync(ct);
            return folder.ToFolderResponse();
        }
    }
}
