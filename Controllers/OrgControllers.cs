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
    public class BranchesController : ControllerBase
    {
        private readonly IOrgRepository _repo;

        public BranchesController(IOrgRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<BranchDto>>>> GetAll()
        {
            var branches = await _repo.GetAllBranchesAsync();
            return Ok(ApiResponse<IEnumerable<BranchDto>>.Ok(branches));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] BranchDto branch)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.SaveBranchAsync(branch, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly IOrgRepository _repo;

        public CompanyController(IOrgRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDto>>>> GetAll()
        {
            var companies = await _repo.GetAllCompaniesAsync();
            return Ok(ApiResponse<IEnumerable<CompanyDto>>.Ok(companies));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] CompanyDto company)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var action = company.RowID > 0 ? "Update" : "Insert";
            var (success, message) = await _repo.SaveCompanyAsync(company, action, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }
    }
}