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
    public class QRCodeController : ControllerBase
    {
        private readonly IQRCodeRepository _repo;

        public QRCodeController(IQRCodeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("history")]
        public async Task<ActionResult<ApiResponse<IEnumerable<QRPrintDto>>>> GetHistory(
            [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var history = await _repo.GetHistoryAsync(from, to);
            return Ok(ApiResponse<IEnumerable<QRPrintDto>>.Ok(history));
        }

        [HttpGet("history/{srNo:int}")]
        public async Task<ActionResult<ApiResponse<QRPrintDto>>> GetHistoryById(int srNo)
        {
            var item = await _repo.GetHistoryByIdAsync(srNo);
            if (item == null)
                return NotFound(ApiResponse<QRPrintDto>.Fail("Record not found."));
            return Ok(ApiResponse<QRPrintDto>.Ok(item));
        }

        [HttpGet("serial/{serialNo}")]
        public async Task<ActionResult<ApiResponse<QRPrintDto>>> GetBySerialNo(string serialNo)
        {
            var item = await _repo.GetBySerialNoAsync(serialNo);
            if (item == null)
                return NotFound(ApiResponse<QRPrintDto>.Fail("Record not found."));
            return Ok(ApiResponse<QRPrintDto>.Ok(item));
        }

        [HttpGet("qrcode/{qrCodeNo}")]
        public async Task<ActionResult<ApiResponse<QRPrintDto>>> GetByQRCodeNo(string qrCodeNo)
        {
            var item = await _repo.GetByQRCodeNoAsync(qrCodeNo);
            if (item == null)
                return NotFound(ApiResponse<QRPrintDto>.Fail("Record not found."));
            return Ok(ApiResponse<QRPrintDto>.Ok(item));
        }

        [HttpGet("batch/{batchCode}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<QRPrintDto>>>> GetByBatchCode(string batchCode)
        {
            var items = await _repo.GetByBatchCodeAsync(batchCode);
            return Ok(ApiResponse<IEnumerable<QRPrintDto>>.Ok(items));
        }

        [HttpGet("counter/{macAddress}")]
        public async Task<ActionResult<ApiResponse<PrintCounterDto>>> GetCounter(string macAddress)
        {
            var counter = await _repo.GetCounterAsync(macAddress);
            if (counter == null)
                return NotFound(ApiResponse<PrintCounterDto>.Fail("Counter not found."));
            return Ok(ApiResponse<PrintCounterDto>.Ok(counter));
        }

        [HttpPost("counter/update")]
        public async Task<ActionResult<ApiResponse<string>>> UpdateCounter([FromBody] PrintCounterDto counter)
        {
            var createdBy = User.Identity?.Name ?? "SYSTEM";
            var (success, message) = await _repo.UpdateCounterAsync(counter, createdBy);
            return success
                ? Ok(ApiResponse<string>.Ok(message, message))
                : BadRequest(ApiResponse<string>.Fail(message));
        }

        [HttpPost("sequence")]
        public async Task<ActionResult<ApiResponse<string>>> GetSequence([FromBody] QRSequenceRequest request)
        {
            var sequence = await _repo.GetSequenceAsync(request.CustomerPartNo, request.Method);
            return Ok(ApiResponse<string>.Ok(sequence, "Sequence generated successfully."));
        }

        [HttpGet("shift/{machineCode}")]
        public async Task<ActionResult<ApiResponse<string>>> GetCurrentShift(string machineCode)
        {
            var shift = await _repo.GetCurrentShiftAsync(machineCode);
            if (string.IsNullOrEmpty(shift))
                return NotFound(ApiResponse<string>.Fail("Shift not found."));
            return Ok(ApiResponse<string>.Ok(shift, "Current shift retrieved."));
        }

        [HttpPost("generate")]
        public async Task<ActionResult<ApiResponse<QRPrintDto>>> Generate([FromBody] ManualPrintRequest request)
        {
            request.CreatedBy = User.Identity?.Name ?? "SYSTEM";
            var result = await _repo.GenerateQRCodeAsync(request);
            if (result == null)
                return BadRequest(ApiResponse<QRPrintDto>.Fail("Failed to generate QR Code."));
            return Ok(ApiResponse<QRPrintDto>.Ok(result, "QR Code generated successfully."));
        }

        [HttpPost("manual-print")]
        public async Task<ActionResult<ApiResponse<IEnumerable<QRPrintDto>>>> ManualPrint(
            [FromBody] ManualPrintRequest request, [FromQuery] string reason = "Manual Print")
        {
            request.CreatedBy = User.Identity?.Name ?? "SYSTEM";
            var results = await _repo.ManualPrintAsync(request, reason);
            return Ok(ApiResponse<IEnumerable<QRPrintDto>>.Ok(results, "Manual print completed successfully."));
        }
    }
}