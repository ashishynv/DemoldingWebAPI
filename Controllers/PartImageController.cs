using DemoldingWebAPI.Models;
using DemoldingWebAPI.Models.Common;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoldingWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PartImageController : ControllerBase
    {
        private readonly IPartImageRepository _repo;

        public PartImageController(IPartImageRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("upload")]
        public async Task<ActionResult<ApiResponse<string>>> Upload([FromBody] PartImageDto image)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UploadAsync(image, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("update")]
        public async Task<ActionResult<ApiResponse<string>>> Update([FromBody] PartImageDto image)
        {
            var modifiedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(image, modifiedBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpGet("{erpCode}")]
        public async Task<ActionResult<ApiResponse<PartImageDto>>> GetByERPCode(string erpCode)
        {
            var image = await _repo.GetByERPCodeAsync(erpCode);
            if (image == null)
                return NotFound(ApiResponse<PartImageDto>.Fail("Image not found."));
            return Ok(ApiResponse<PartImageDto>.Ok(image));
        }

        [HttpDelete("{erpCode}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(string erpCode)
        {
            var rows = await _repo.DeleteAsync(erpCode);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Image deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Image not found."));
        }

        [HttpPost("mark/selection")]
        public async Task<ActionResult<ApiResponse<string>>> SaveMarking([FromBody] PartMarkSelectionDto selection)
        {
            var (success, message) = await _repo.SaveMarkingAsync(selection);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpGet("mark/{erpCode}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<PartMarkSelectionDto>>>> GetMarkings(string erpCode)
        {
            var markings = await _repo.GetMarkingsAsync(erpCode);
            return Ok(ApiResponse<IEnumerable<PartMarkSelectionDto>>.Ok(markings));
        }

        [HttpDelete("mark/{erpCode}/{selectionCode}")]
        public async Task<ActionResult<ApiResponse<string>>> DeleteMarking(string erpCode, string selectionCode)
        {
            var rows = await _repo.DeleteMarkingAsync(erpCode, selectionCode);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Marking deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Marking not found."));
        }
    }
}