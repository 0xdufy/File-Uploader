using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.FileDto
{
    public class UploadFileRequest
    {
        public IFormFile file { get; set; }
        public Guid? FolderId { get; set; }
    }
}
