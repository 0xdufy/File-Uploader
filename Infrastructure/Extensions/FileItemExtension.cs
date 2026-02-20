using Application.DTOs.FileDto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Extensions
{
    public static class FileItemExtension
    {
        public static FileItemResponse ToFileItemResponse(this FileItem fileItem)
        {
            return new FileItemResponse
            {
                Id = fileItem.Id,
                FolderId = fileItem.FolderId,
                OriginalName = fileItem.OriginalName,
                StoredName = fileItem.StoredName,
                MimeType = fileItem.MimeType,
                SizeInBytes = fileItem.SizeInBytes,
                CreatedAt = fileItem.CreatedAt,
                DownloadUrl = fileItem.StoragePath,
                AccessPolicy = fileItem.AccessPolicy
            };
        }
    }
}
