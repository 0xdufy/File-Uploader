using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class FileItemShare
    {
        public Guid Id { get; set; }
        public Guid FileId { get; set; }
        public FileItem File { get; set; } = default!;
        public string SharedWithEmail { get; set; } = default!;
        public DateTime SharedAt { get; set; } = DateTime.Now;
    }
}
