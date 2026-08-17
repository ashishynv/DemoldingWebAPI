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
    public class PrintTemplateController : ControllerBase
    {
        private readonly IPrintTemplateRepository _repo;

        public PrintTemplateController(IPrintTemplateRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<PrintTemplateDto>>>> GetAll()
        {
            var templates = await _repo.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<PrintTemplateDto>>.Ok(templates));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<PrintTemplateDto>>> GetById(int id)
        {
            var template = await _repo.GetByIdAsync(id);
            if (template == null)
                return NotFound(ApiResponse<PrintTemplateDto>.Fail("Template not found."));
            return Ok(ApiResponse<PrintTemplateDto>.Ok(template));
        }

        [HttpGet("name/{name}")]
        public async Task<ActionResult<ApiResponse<PrintTemplateDto>>> GetByName(string name)
        {
            var template = await _repo.GetByNameAsync(name);
            if (template == null)
                return NotFound(ApiResponse<PrintTemplateDto>.Fail("Template not found."));
            return Ok(ApiResponse<PrintTemplateDto>.Ok(template));
        }

        [HttpGet("tag-info")]
        public IActionResult GetTagInfo()
        {
            var tags = new[]
            {
                new { Tag = "{ItemName}", Description = "Item Name" },
                new { Tag = "{CustomerPartNo}", Description = "Customer Part Number" },
                new { Tag = "{DateTime}", Description = "Date and Time" },
                new { Tag = "{BarCode}", Description = "Bar Code Number" },
                new { Tag = "{NickName}", Description = "Nick Name" },
                new { Tag = "{ItemCode}", Description = "Item Code" },
                new { Tag = "{SMCPartNo}", Description = "SMC Part Number" },
                new { Tag = "{MOLDNo}", Description = "Mold Number" },
                new { Tag = "{LineNo}", Description = "Line/Machine Number" },
                new { Tag = "{ShiftCode}", Description = "Shift Code" },
                new { Tag = "{UniqueNo}", Description = "Unique Number" },
                new { Tag = "{CreateTime}", Description = "Create Time" }
            };
            return Ok(ApiResponse<IEnumerable<object>>.Ok(tags, "Tag info retrieved successfully."));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<string>>> Create([FromBody] PrintTemplateDto template)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.CreateAsync(template, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Update(int id, [FromBody] PrintTemplateDto template)
        {
            template.RowID = id;
            var modifiedBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateAsync(template, modifiedBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0
                ? Ok(ApiResponse<string>.Ok("Deleted", "Template deleted successfully."))
                : NotFound(ApiResponse<string>.Fail("Template not found."));
        }
    }
}