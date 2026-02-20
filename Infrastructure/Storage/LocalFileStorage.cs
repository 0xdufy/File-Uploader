using Application.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _root;
        public LocalFileStorage(string root)
        {
            _root = root;
        }
        public Task DeleteAsync(string relativePath, CancellationToken ct)
        {
            var relativePathFixes = relativePath.Replace('/', Path.DirectorySeparatorChar);
            var absolutePath = Path.Combine(_root, relativePathFixes);
            if(File.Exists(absolutePath))
                File.Delete(absolutePath);
            return Task.CompletedTask;
        }

        public Task<Stream> OpenReadAsync(string relativePath, CancellationToken ct)
        {
            var relativePathFixes = relativePath.Replace('/', Path.DirectorySeparatorChar);
            var absolutePath = Path.Combine(_root, relativePathFixes);
            Stream stream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
            return Task.FromResult(stream);
        }

        public async Task<StoredFileResult> SaveAsync(Stream fileStream, string originalName, CancellationToken ct)
        {
            var ext = Path.GetExtension(originalName);
            var storedName = $"{Guid.NewGuid()}{ext}";

            var now = DateTime.Now;
            var relativeDir = Path.Combine("uploads", now.ToString("yyyy"), now.ToString("MM"));
            var absoluteDir = Path.Combine(_root, relativeDir);

            Directory.CreateDirectory(absoluteDir);

            var relativePath = Path.Combine(relativeDir, storedName);
            var absilutePath = Path.Combine(_root, relativePath);

            await using var fs = new FileStream
                 (absilutePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await fileStream.CopyToAsync(fs, ct);
            return new StoredFileResult(storedName, relativePath.Replace('\\', '/'));
        }
    }
}
