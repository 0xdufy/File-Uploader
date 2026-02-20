using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class FolderRepository : IFolderRepository
    {
        private readonly AppDbContext _context;
        public FolderRepository(AppDbContext context)
        {
            _context = context;
        }
        public Task AddAsync(Folder folder, CancellationToken ct)
            => _context.Folders.AddAsync(folder, ct).AsTask();

        public void Delete(Folder folder)
            => _context.Folders.Remove(folder);

        public Task<Folder?> GetByIdAsync(Guid id, CancellationToken ct)
            => _context.Folders.FirstOrDefaultAsync(f => f.Id == id, ct);

        public Task<List<Folder>> ListByOwnerAsync(Guid ownerId, CancellationToken ct)
            => _context.Folders.Where(f => f.OwnerUserId == ownerId)
                .OrderDescending()
                .ToListAsync(ct);

        public Task SaveChangesAsync(CancellationToken ct)
            => _context.SaveChangesAsync(ct);
    }
}
