using DemoldingWebAPI.Helpers;
using DemoldingWebAPI.Models.Common;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace DemoldingWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;
        private readonly JwtTokenHelper _jwt;

        public AuthController(IAuthRepository authRepo, JwtTokenHelper jwt)
        {
            _authRepo = authRepo;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmpCode) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(ApiResponse<LoginResponse>.Fail("Employee code and password are required."));

            var empCode = request.EmpCode.Trim().ToUpper();

            var user = await _authRepo.ValidateUserAsync(empCode);
            if (user == null)
                return Unauthorized(ApiResponse<LoginResponse>.Fail("Invalid User ID."));

            if (!user.PWD.Equals(request.Password.Trim()))
                return Unauthorized(ApiResponse<LoginResponse>.Fail("Incorrect Password."));

            var role = user.IsAdmin ? "Admin" : (user.UserRole ?? "Operator");
            var token = _jwt.GenerateToken(user.EmpCode, role, user.IsAdmin);

            var response = new LoginResponse
            {
                EmpCode = user.EmpCode,
                DisplayName = user.Display ?? user.EmpCode,
                CompanyName = user.CompanyName ?? string.Empty,
                IsAdmin = user.IsAdmin,
                UserRole = role,
                Token = token
            };

            return Ok(ApiResponse<LoginResponse>.Ok(response, "Login successful"));
        }
    }
}