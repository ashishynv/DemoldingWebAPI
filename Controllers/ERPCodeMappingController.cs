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
    public class ERPCodeMappingController : ControllerBase
    {
        private readonly IERPCodeMappingRepository _repo;

        public ERPCodeMappingController(IERPCodeMappingRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ERPCodeMappingDto>>>> GetAll()
        {
            var mappings = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ERPCodeMappingDto>>.Ok(mappings));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ERPCodeMappingDto>>> GetById(int id)
        {
            var mapping = await _repo.GetByIdAsync(id);
            if (mapping == null)
                return NotFound(ApiResponse<ERPCodeMappingDto>.Fail("Mapping not found."));
            return Ok(ApiResponse<ERPCodeMappingDto>.Ok(mapping));
        }

        [HttpGet("customer/{partNo}")]
        public async Task<ActionResult<ApiResponse<ERPCodeMappingDto>>> GetByCustomerPartNo(string partNo)
        {
            var mapping = await _repo.GetByCustomerPartNoAsync(partNo);
            if (mapping == null)
                return NotFound(ApiResponse<ERPCodeMappingDto>.Fail("Mapping not found."));
            return Ok(ApiResponse<ERPCodeMappingDto>.Ok(mapping));
        }

        [HttpGet("erp/{erpCode}")]
        public async Task<ActionResult<ApiResponse<ERPCodeMappingDto>>> GetByERPCode(string erpCode)
        {
            var mapping = await _repo.GetByERPCodeAsync(erpCode);
            if (mapping == null)
                return NotFound(ApiResponse<ERPCodeMappingDto>.Fail("Mapping not found."));
            return Ok(ApiResponse<ERPCodeMappingDto>.Ok(mapping));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] ERPCodeMappingDto mapping)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(mapping, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, [FromBody] ERPCodeMappingDto mapping)
        {
            mapping.RowID = id;
            var modifiedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(mapping, modifiedBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Mapping deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Mapping not found."));
        }
    }
}