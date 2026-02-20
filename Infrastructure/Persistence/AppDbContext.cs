using Domain.Entities;
using Infrastructure.Persistence.Config;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FileItem> Files { get; set; }
        public DbSet<Folder> Folders { get; set; }
        public DbSet<FileItemShare> FileShares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new FolderConfig());
            modelBuilder.ApplyConfiguration(new FileItemConfig());
            modelBuilder.ApplyConfiguration(new FileItemShareConfig());
        }
    }
}
