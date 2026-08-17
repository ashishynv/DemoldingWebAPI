using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IQRCodeRepository
    {
        Task<IEnumerable<QRPrintDto>> GetHistoryAsync(DateTime? from, DateTime? to);
        Task<QRPrintDto?> GetHistoryByIdAsync(int srNo);
        Task<QRPrintDto?> GetBySerialNoAsync(string serialNo);
        Task<QRPrintDto?> GetByQRCodeNoAsync(string qrCodeNo);
        Task<IEnumerable<QRPrintDto>> GetByBatchCodeAsync(string batchCode);
        Task<PrintCounterDto?> GetCounterAsync(string macAddress);
        Task<(bool Success, string Message)> UpdateCounterAsync(PrintCounterDto counter, string createdBy);
        Task<string> GetSequenceAsync(string customerPartNo, int method);
        Task<string> GetCurrentShiftAsync(string machineCode);
        Task<QRPrintDto?> GenerateQRCodeAsync(ManualPrintRequest request);
        Task<IEnumerable<QRPrintDto>> ManualPrintAsync(ManualPrintRequest request, string reason);
    }
}