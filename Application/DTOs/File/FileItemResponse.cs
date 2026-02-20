using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.FileDto
{
    public class FileItemResponse
    {
        public Guid Id { get; set; }

        public Guid? FolderId { get; set; }

        public string OriginalName { get; set; } = default!;
        public string StoredName { get; set; } = default!;
        public string MimeType { get; set; } = default!;
        public long SizeInBytes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string DownloadUrl { get; set; } = default!;

        public AccessPolicy AccessPolicy { get; set; } = AccessPolicy.Private;
    }
}
