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
    public class AppLogsController : ControllerBase
    {
        private readonly IAppLogsRepository _repo;

        public AppLogsController(IAppLogsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<AppLogDto>>>> GetAll(
            [FromQuery] string? machineCode, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var logs = await _repo.GetAllAsync(machineCode, from, to);
            return Ok(ApiResponse<IEnumerable<AppLogDto>>.Ok(logs));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<AppLogDto>>> GetById(int id)
        {
            var log = await _repo.GetByIdAsync(id);
            if (log == null)
                return NotFound(ApiResponse<AppLogDto>.Fail("Log not found."));
            return Ok(ApiResponse<AppLogDto>.Ok(log));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] AppLogDto log)
        {
            var (success, message) = await _repo.CreateAsync(log);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Log deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Log not found."));
        }
    }
}