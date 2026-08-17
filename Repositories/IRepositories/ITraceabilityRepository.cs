namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface ITraceabilityRepository
    {
        Task<dynamic?> GetByQRCodeNoAsync(string qrCodeNo);
        Task<dynamic?> GetBySerialNoAsync(string serialNo);
        Task<IEnumerable<dynamic>> GetByBatchCodeAsync(string batchCode);
        Task<IEnumerable<dynamic>> GetParametersAsync(string stringRowId);
    }
}