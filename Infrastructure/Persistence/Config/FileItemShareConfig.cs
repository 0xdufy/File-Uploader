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
    public class FileItemShareConfig : IEntityTypeConfiguration<FileItemShare>
    {
        public void Configure(EntityTypeBuilder<FileItemShare> builder)
        {
            builder.HasKey(fis => fis.Id);
        }
    }
}
