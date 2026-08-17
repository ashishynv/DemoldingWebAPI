using DemoldingWebAPI.Models.Common;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoldingWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TraceabilityController : ControllerBase
    {
        private readonly ITraceabilityRepository _repo;

        public TraceabilityController(ITraceabilityRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("{qrCodeNo}")]
        public async Task<ActionResult<ApiResponse<dynamic>>> GetByQRCodeNo(string qrCodeNo)
        {
            var result = await _repo.GetByQRCodeNoAsync(qrCodeNo);
            if (result == null)
                return NotFound(ApiResponse<dynamic>.Fail("Record not found."));
            return Ok(ApiResponse<dynamic>.Ok(result, "Traceability details retrieved."));
        }

        [HttpGet("serial/{serialNo}")]
        public async Task<ActionResult<ApiResponse<dynamic>>> GetBySerialNo(string serialNo)
        {
            var result = await _repo.GetBySerialNoAsync(serialNo);
            if (result == null)
                return NotFound(ApiResponse<dynamic>.Fail("Record not found."));
            return Ok(ApiResponse<dynamic>.Ok(result, "Traceability details retrieved."));
        }

        [HttpGet("batch/{batchCode}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> GetByBatchCode(string batchCode)
        {
            var results = await _repo.GetByBatchCodeAsync(batchCode);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(results, "Traceability details retrieved."));
        }

        [HttpGet("parameters/{stringRowId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<dynamic>>>> GetParameters(string stringRowId)
        {
            var results = await _repo.GetParametersAsync(stringRowId);
            return Ok(ApiResponse<IEnumerable<dynamic>>.Ok(results, "Parameters retrieved."));
        }
    }
}