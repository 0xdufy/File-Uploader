using Application.Repositories;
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
    public class FileShareRepository : IFileShareRepository
    {
        private readonly AppDbContext _context;
        public FileShareRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(FileItemShare fileShare, CancellationToken ct)
            => await _context.FileShares.AddAsync(fileShare, ct);

        public async Task<bool?> IsSharedAsync(Guid fileId, string email, CancellationToken ct)
            => await _context.FileShares
                .AnyAsync(f => f.FileId == fileId && f.SharedWithEmail == email, ct);

        public async Task RemoveAsync(Guid fileId, string email, CancellationToken ct)
        {
            var record = await _context.FileShares
                .FirstOrDefaultAsync(f => f.FileId == fileId && f.SharedWithEmail == email, ct);
            if(record != null)
            {
                _context.FileShares.Remove(record);
            }
        }

        public async Task SaveChangesAsync(CancellationToken ct)
            => await _context.SaveChangesAsync(ct);
    }
}
