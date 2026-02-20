using Application.DTOs.Folder;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoldersController : ControllerBase
    {
        private readonly IFolderService _folderService;
        public FoldersController(IFolderService folderService)
        {
            _folderService = folderService;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] string folderName, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var response = await _folderService.CreateFolderAsync(ownerId, folderName, ct);
            return Created($"/folder/{response.Id}", response);
        }
        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var folders = await _folderService.GetFoldersByOwnerAsync(ownerId, ct);
            return Ok(folders);
        }
        [HttpPut("delete/{folderId}")]
        public async Task<IActionResult> Delete(Guid folderId, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var success = await _folderService.DeleteFolderAsync(folderId, ownerId, ct);
                if (!success)
                    return NotFound("Folder is not found");
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
        [HttpPut("rename/{folderId:guid}")]
        public async Task<IActionResult> Rename(Guid folderId, [FromBody] string newFolderName, CancellationToken ct)
        {
            var ownerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            try
            {
                var updatedFolder = await _folderService.RenameAsync(folderId, ownerId, newFolderName, ct);
                if (updatedFolder is null)
                    return NotFound("Folder is not found");
                return Ok(updatedFolder);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
