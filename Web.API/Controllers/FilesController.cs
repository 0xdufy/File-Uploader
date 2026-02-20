using Application.DTOs.FileDto;
using Application.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly IConfiguration _config;
        public FilesController(IFileService fileService, IConfiguration config)
        {
            _fileService = fileService;
            _config = config;
        }
        [HttpGet]
        public async Task<IActionResult> GetFiles([FromQuery] Guid folderId, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var files = await _fileService.GetByOwnerIdAsync(ownerId, folderId, ct);
            foreach (var file in files)
            {
                file.DownloadUrl = $"/files/{file.Id}/download";
            }
            return Ok(files);
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] UploadFileRequest request, CancellationToken ct)
        {
            if (request.file == null || request.file.Length == 0)
                return BadRequest("No file uploaded.");
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            using var stream = request.file.OpenReadStream();
            var uploadedFile = await _fileService
                .UploadFileAsync(ownerId, stream, request.file.FileName, request.file.ContentType, request.file.Length, ct);
            uploadedFile.DownloadUrl = $"/files/{uploadedFile.Id}/download";
            return Created($"/files/{uploadedFile.Id}", uploadedFile);
        }
        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadFile(Guid id, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var downloadResponse = await _fileService.DownloadAsync(id, ownerId,"test@gmail.com", true, ct);
                if (downloadResponse == null)
                    return NotFound();
                return File(downloadResponse.Content, downloadResponse.MimeType, downloadResponse.FileName);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
        public record UpdateFileFolderRequest(Guid FolderId);
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFileFolderRequest request, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var result = await _fileService.UpdateFolderAsync(id, ownerId, request.FolderId, ct);
                if (result == null)
                    return NotFound();
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var result = await _fileService.DeleteFileAsync(id, ownerId, ct);
                if (!result)
                    return NotFound();
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
        public record UpdateAccessPolicy(AccessPolicy AccessPolicy);
        [HttpPatch("{id:guid}/policy")]
        public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] UpdateAccessPolicy policy, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var result = await _fileService.UpdateAccessPolicyAsync(id, ownerId, policy.AccessPolicy, ct);
                if (result is null)
                    return NotFound();
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
        public record ShareFileRequest(string Email);
        [HttpPatch("{id:guid}/share")]
        public async Task<IActionResult> ShareFile(Guid id, [FromBody] ShareFileRequest request, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var result = await _fileService.ShareFileAsync(id, ownerId, request.Email, ct);
                if (result is null)
                    return NotFound();
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
