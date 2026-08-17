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
    public class BC365AgentController : ControllerBase
    {
        private readonly IBC365AgentRepository _repo;

        public BC365AgentController(IBC365AgentRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<BC365AgentDto>>>> GetAll()
        {
            var agents = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<BC365AgentDto>>.Ok(agents));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<BC365AgentDto>>> GetById(int id)
        {
            var agent = await _repo.GetByIdAsync(id);
            if (agent == null)
                return NotFound(ApiResponse<BC365AgentDto>.Fail("Agent not found."));
            return Ok(ApiResponse<BC365AgentDto>.Ok(agent));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] BC365AgentDto agent)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(agent, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, [FromBody] BC365AgentDto agent)
        {
            agent.ID = id;
            var modifiedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(agent, modifiedBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Agent deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Agent not found."));
        }

        [HttpPost("execute/{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Execute(int id)
        {
            var result = await _repo.ExecuteAsync(id);
            return Ok(ApiResponse<string>.Ok(result, "Agent executed successfully."));
        }
    }
}