using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IFolderRepository
    {
        Task<Folder?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Folder>> ListByOwnerAsync(Guid ownerId, CancellationToken ct);
        Task AddAsync(Folder folder, CancellationToken ct);
        void Delete(Folder folder);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
