namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IProductionRepository
    {
        Task<IEnumerable<dynamic>> GetItemWiseProductionAsync(string machineCode, DateTime from, DateTime to);
        Task<IEnumerable<dynamic>> GetMoldWiseProductionAsync(string machineCode, DateTime from, DateTime to);
        Task<IEnumerable<dynamic>> GetPlantRunningDetailsAsync(string lineCode, DateTime productionDate);
        Task<IEnumerable<dynamic>> GetLineStatusAsync();
        Task<IEnumerable<dynamic>> GetRejectionSummaryAsync(DateTime fromDate, DateTime toDate, string? machineCode);
    }
}