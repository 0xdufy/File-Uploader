using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IFileRepository
    {
        Task AddAsync(FileItem fileItem, CancellationToken ct);
        Task<FileItem?> GetByIdAsync(Guid id, CancellationToken ct);
        IQueryable<FileItem> GetByOwnerAsync(Guid ownerId, Guid? folderId, CancellationToken ct);
        void Remove(FileItem file);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
