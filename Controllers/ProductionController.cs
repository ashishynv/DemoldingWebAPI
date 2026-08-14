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
    public class ProductionController : ControllerBase
    {
        private readonly IProductionRepository _repo;

        public ProductionController(IProductionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("item-wise")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> ItemWise(
            [FromQuery] string machineCode, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var data = await _repo.GetItemWiseProductionAsync(machineCode, from, to);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(data));
        }

        [HttpGet("mold-wise")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> MoldWise(
            [FromQuery] string machineCode, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var data = await _repo.GetMoldWiseProductionAsync(machineCode, from, to);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(data));
        }

        [HttpGet("plant-running")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> PlantRunning(
            [FromQuery] string lineCode, [FromQuery] DateTime productionDate)
        {
            var data = await _repo.GetPlantRunningDetailsAsync(lineCode, productionDate);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(data));
        }

        [HttpGet("line-status")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> LineStatus()
        {
            var data = await _repo.GetLineStatusAsync();
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(data));
        }

        [HttpGet("rejection-summary")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> RejectionSummary(
            [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] string? machineCode)
        {
            var data = await _repo.GetRejectionSummaryAsync(fromDate, toDate, machineCode);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(data));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ManualPrintController : ControllerBase
    {
        private readonly IManualPrintRepository _repo;

        public ManualPrintController(IManualPrintRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> GetByDate(
            [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var data = await _repo.GetByDateAsync(from, to);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(data));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> Save(
            [FromBody] ManualPrintRequest request, [FromQuery] string reason = "Manual Print")
        {
            var result = await _repo.SaveAsync(request, reason);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(result, "Print code generated successfully."));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UsersController(IUserRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetAll()
        {
            var users = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<UserDto>>.Ok(users));
        }

        [HttpGet("{empCode}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetByEmpCode(string empCode)
        {
            var user = await _repo.GetByEmpCodeAsync(empCode);
            if (user == null)
                return NotFound(ApiResponse<UserDto>.Fail("User not found."));
            return Ok(ApiResponse<UserDto>.Ok(user));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] CreateUserRequest request)
        {
            request.CreatedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(request);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{empCode}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(string empCode, [FromBody] CreateUserRequest request)
        {
            request.EmpCode = empCode;
            request.CreatedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(request);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{empCode}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(string empCode)
        {
            var rows = await _repo.DeleteAsync(empCode);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "User deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("User not found."));
        }
    }
}