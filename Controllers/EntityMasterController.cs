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
    public class EntityMasterController : ControllerBase
    {
        private readonly IEntityMasterRepository _repo;

        public EntityMasterController(IEntityMasterRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<EntityMasterDto>>>> GetAll()
        {
            var entities = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<EntityMasterDto>>.Ok(entities));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<EntityMasterDto>>> GetById(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
                return NotFound(ApiResponse<EntityMasterDto>.Fail("Entity not found."));
            return Ok(ApiResponse<EntityMasterDto>.Ok(entity));
        }

        [HttpGet("code/{entityCode}")]
        public async Task<ActionResult<ApiResponse<EntityMasterDto>>> GetByCode(string entityCode)
        {
            var entity = await _repo.GetByCodeAsync(entityCode);
            if (entity == null)
                return NotFound(ApiResponse<EntityMasterDto>.Fail("Entity not found."));
            return Ok(ApiResponse<EntityMasterDto>.Ok(entity));
        }

        [HttpGet("type/{entityType}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<EntityMasterDto>>>> GetByType(string entityType)
        {
            var entities = await _repo.GetByTypeAsync(entityType);
            return Ok(ApiResponse<IEnumerable<EntityMasterDto>>.Ok(entities));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] EntityMasterDto entity)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(entity, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, [FromBody] EntityMasterDto entity)
        {
            entity.RowID = id;
            var modifiedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(entity, modifiedBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Entity deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Entity not found."));
        }
    }
}