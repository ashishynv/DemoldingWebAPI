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
    public class ItemsController : ControllerBase
    {
        private readonly IItemRepository _repo;

        public ItemsController(IItemRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ItemDto>>>> GetAll()
        {
            var items = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ItemDto>>.Ok(items));
        }

        [HttpGet("{rowId:decimal}")]
        public async Task<ActionResult<ApiResponse<ItemDto>>> GetById(decimal rowId)
        {
            var item = await _repo.GetByRowIdAsync(rowId);
            if (item == null)
                return NotFound(ApiResponse<ItemDto>.Fail("Item not found."));
            return Ok(ApiResponse<ItemDto>.Ok(item));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] ItemDto item)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(item, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{rowId:decimal}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(decimal rowId, [FromBody] ItemDto item)
        {
            item.RowID = rowId;
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(item, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{rowId:decimal}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(decimal rowId)
        {
            var rows = await _repo.DeleteAsync(rowId);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Item deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Item not found."));
        }
    }
}