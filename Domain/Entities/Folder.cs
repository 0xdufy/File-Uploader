using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Folder
    {
        public Guid Id { get; set; }
        public Guid OwnerUserId { get; set; }
        public string? Name { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<FileItem> Files { get; set; } = new List<FileItem>();
    }
}
