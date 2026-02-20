using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Storage
{
    public record StoredFileResult(string StoredName, string RelativePath);
    public interface IFileStorage
    {
        Task<StoredFileResult> SaveAsync(Stream fileStream, string originalName, CancellationToken ct);
        Task<Stream> OpenReadAsync(string relativePath, CancellationToken ct);
        Task DeleteAsync(string relativePath, CancellationToken ct);
    }
}
