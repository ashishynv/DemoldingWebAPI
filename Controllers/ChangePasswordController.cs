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
    public class ChangePasswordController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public ChangePasswordController(IUserRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> ChangePassword(
            [FromBody] ChangePasswordRequest request)
        {
            var empCode = User.Identity?.Name;
            if (string.IsNullOrEmpty(empCode))
                return Unauthorized(ApiResponse<string>.Fail("User not authenticated."));

            var (success, message) = await _repo.ChangePasswordAsync(empCode, request);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPost("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<string>>> ChangeAdminPassword(
            [FromBody] ChangePasswordRequest request)
        {
            var (success, message) = await _repo.ChangeAdminPasswordAsync(request);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }
    }
}