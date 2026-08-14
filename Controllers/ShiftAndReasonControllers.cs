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
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftRepository _repo;

        public ShiftsController(IShiftRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ShiftDto>>>> GetAll()
        {
            var shifts = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ShiftDto>>.Ok(shifts));
        }

        [HttpGet("{rowId:int}")]
        public async Task<ActionResult<ApiResponse<ShiftDto>>> GetById(int rowId)
        {
            var shift = await _repo.GetByRowIdAsync(rowId);
            if (shift == null)
                return NotFound(ApiResponse<ShiftDto>.Fail("Shift not found."));
            return Ok(ApiResponse<ShiftDto>.Ok(shift));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] ShiftDto shift)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(shift, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{rowId:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int rowId, [FromBody] ShiftDto shift)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(rowId, shift, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{rowId:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int rowId)
        {
            var rows = await _repo.DeleteAsync(rowId);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Shift deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Shift not found."));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RejectionReasonsController : ControllerBase
    {
        private readonly IReasonCodeRepository _repo;

        public RejectionReasonsController(IReasonCodeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ReasonCodeDto>>>> GetAll()
        {
            var reasons = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ReasonCodeDto>>.Ok(reasons));
        }

        [HttpGet("{reasonCode}")]
        public async Task<ActionResult<ApiResponse<ReasonCodeDto>>> GetByCode(string reasonCode)
        {
            var reason = await _repo.GetByCodeAsync(reasonCode);
            if (reason == null)
                return NotFound(ApiResponse<ReasonCodeDto>.Fail("Reason code not found."));
            return Ok(ApiResponse<ReasonCodeDto>.Ok(reason));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Save([FromBody] ReasonCodeDto reason)
        {
            var (success, message) = await _repo.SaveAsync(reason);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{reasonCode}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(string reasonCode)
        {
            var rows = await _repo.DeleteAsync(reasonCode);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Reason code deleted."))
                : NotFound(ApiResponse<string>.Fail("Reason code not found."));
        }
    }
}