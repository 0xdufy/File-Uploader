using Application.DTOs.FileDto;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IFileService
    {
        Task<FileItemResponse> UploadFileAsync
            (Guid ownerId, Stream content, string originalName, string mimeType, long sizeBytes, CancellationToken ct);
        Task<DownloadFileResponse?> DownloadAsync
            (Guid fileId, Guid RequstedUserId, string? email, bool isAuthencaticated, CancellationToken ct);
        Task<bool?> UpdateFolderAsync(Guid fileId, Guid ownerId, Guid folderId, CancellationToken ct);
        Task<bool> DeleteFileAsync(Guid fileId, Guid ownerId, CancellationToken ct);
        Task<bool?> UpdateAccessPolicyAsync(Guid fileId, Guid ownerId, AccessPolicy accessPolicy, CancellationToken ct);
        Task<bool?> ShareFileAsync(Guid fileId, Guid ownerId, string email, CancellationToken ct);
        Task<List<FileItemResponse>> GetByOwnerIdAsync(Guid ownerId, Guid? folderId, CancellationToken ct);
    }
}
