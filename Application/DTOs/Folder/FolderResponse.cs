using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Folder
{
    public class FolderResponse
    {
        public Guid Id { get; set; }
        public Guid OwnerUserId { get; set; }
        public string? Name { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
