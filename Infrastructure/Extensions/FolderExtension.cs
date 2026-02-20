using Application.DTOs.Folder;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Extensions
{
    public static class FolderExtension
    {
        public static FolderResponse ToFolderResponse(this Folder folder)
        {
            return new FolderResponse
            {
                Id = folder.Id,
                OwnerUserId = folder.OwnerUserId,
                Name = folder.Name,
                CreatedAt = folder.CreatedAt
            };
        }
    }
}
