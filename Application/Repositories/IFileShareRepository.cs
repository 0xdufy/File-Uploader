using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface IFileShareRepository
    {
        Task AddAsync(FileItemShare fileShare, CancellationToken ct);
        Task<bool?> IsSharedAsync(Guid fileId, string email, CancellationToken ct);
        Task RemoveAsync(Guid fileId, string email, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
