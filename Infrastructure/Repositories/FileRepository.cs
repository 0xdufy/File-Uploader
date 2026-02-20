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
    public class FileRepository : IFileRepository
    {
        private readonly AppDbContext _context;
        public FileRepository(AppDbContext context)
        {
            _context = context;
        }
        public Task AddAsync(FileItem fileItem, CancellationToken ct)
            => _context.Files.AddAsync(fileItem, ct).AsTask();

        public Task<FileItem?> GetByIdAsync(Guid id, CancellationToken ct)
            => _context.Files.FirstOrDefaultAsync(f => f.Id == id, ct);

        public IQueryable<FileItem> GetByOwnerAsync(Guid ownerId, Guid? folderId, CancellationToken ct)
        {
            var quire = _context.Files.Where(f => f.OwnerUserId == ownerId);

            if (folderId != Guid.Empty)
                quire = quire.Where(f => f.FolderId == folderId);

            return quire.OrderByDescending(f => f.CreatedAt);
        }

        public void Remove(FileItem file)
            => _context.Files.Remove(file);

        public Task SaveChangesAsync(CancellationToken ct)
            => _context.SaveChangesAsync(ct);
    }
}
