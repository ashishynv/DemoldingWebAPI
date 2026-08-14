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
    public class MachinesController : ControllerBase
    {
        private readonly IMachineRepository _repo;

        public MachinesController(IMachineRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<MachineDto>>>> GetAll()
        {
            var machines = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<MachineDto>>.Ok(machines));
        }

        [HttpGet("{rowId}")]
        public async Task<ActionResult<ApiResponse<MachineDto>>> GetById(decimal rowId)
        {
            var machine = await _repo.GetByRowIdAsync(rowId);
            if (machine == null)
                return NotFound(ApiResponse<MachineDto>.Fail("Machine not found."));
            return Ok(ApiResponse<MachineDto>.Ok(machine));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] MachineDto machine)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(machine, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{rowId}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(decimal rowId, [FromBody] MachineDto machine)
        {
            machine.RowId = rowId;
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(machine, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{rowId}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(decimal rowId)
        {
            var rows = await _repo.DeleteAsync(rowId);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Machine deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Machine not found."));
        }
    }
}