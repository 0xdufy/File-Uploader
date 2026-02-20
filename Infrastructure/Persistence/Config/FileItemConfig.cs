using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Config
{
    public class FileItemConfig : IEntityTypeConfiguration<FileItem>
    {
        public void Configure(EntityTypeBuilder<FileItem> builder)
        {
            builder.HasKey(fi => fi.Id);
            builder.Property(fi => fi.OriginalName).HasMaxLength(255).IsRequired();
            builder.Property(fi => fi.StoredName).HasMaxLength(255).IsRequired();
            builder.Property(fi => fi.MimeType).HasMaxLength(100).IsRequired();
            builder.Property(fi => fi.SizeInBytes).IsRequired();
            builder.Property(fi => fi.StoragePath).HasMaxLength(500).IsRequired();
            builder.Property(fi => fi.AccessPolicy).IsRequired();
        }
    }
}
