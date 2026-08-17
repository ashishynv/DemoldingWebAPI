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
    public class ItemRejectionController : ControllerBase
    {
        private readonly IItemRejectionRepository _repo;

        public ItemRejectionController(IItemRejectionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ItemRejectionDto>>>> GetAll(
            [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var items = await _repo.GetAllAsync(from, to);
            return Ok(ApiResponse<IEnumerable<ItemRejectionDto>>.Ok(items));
        }

        [HttpGet("{serialNo}")]
        public async Task<ActionResult<ApiResponse<ItemRejectionDto>>> GetBySerialNo(string serialNo)
        {
            var item = await _repo.GetBySerialNoAsync(serialNo);
            if (item == null)
                return NotFound(ApiResponse<ItemRejectionDto>.Fail("Record not found."));
            return Ok(ApiResponse<ItemRejectionDto>.Ok(item));
        }

        [HttpGet("machine/{machineCode}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<ItemRejectionDto>>>> GetByMachine(
            string machineCode, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var items = await _repo.GetByMachineAsync(machineCode, from, to);
            return Ok(ApiResponse<IEnumerable<ItemRejectionDto>>.Ok(items));
        }

        [HttpGet("reason-codes")]
        public async Task<ActionResult<ApiResponse<IEnumerable<ReasonCodeDto>>>> GetReasonCodes()
        {
            var codes = await _repo.GetReasonCodesAsync();
            return Ok(ApiResponse<IEnumerable<ReasonCodeDto>>.Ok(codes));
        }

        [HttpPost("reject")]
        public async Task<ActionResult<ApiResponse<string>>> RejectItem([FromBody] ItemQCRequest request)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.RejectItemAsync(request, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPost("accept")]
        public async Task<ActionResult<ApiResponse<string>>> AcceptItem([FromBody] ItemQCRequest request)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.AcceptItemAsync(request, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPost("qc")]
        public async Task<ActionResult<ApiResponse<string>>> UpdateQCStatus([FromBody] ItemQCRequest request)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateQCStatusAsync(request, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }
    }
}