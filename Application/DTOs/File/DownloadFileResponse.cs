using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.FileDto
{
    public class DownloadFileResponse
    {
        public Stream Content { get; set; }
        public string FileName { get; set; } = default!;
        public string MimeType { get; set; } = default!;
    }
}
