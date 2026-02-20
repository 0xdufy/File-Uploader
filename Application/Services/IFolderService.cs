using Application.DTOs.Folder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IFolderService
    {
        Task<FolderResponse> CreateFolderAsync(Guid ownerId, string folderName, CancellationToken ct);
        Task<List<FolderResponse>> GetFoldersByOwnerAsync(Guid ownerId, CancellationToken ct);
        Task<FolderResponse?> RenameAsync(Guid folderId, Guid ownerId, string newFolderName, CancellationToken ct);
        Task<bool> DeleteFolderAsync(Guid folderId, Guid ownerId, CancellationToken ct);
    }
}
