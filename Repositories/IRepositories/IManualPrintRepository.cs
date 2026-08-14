using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IManualPrintRepository
    {
        Task<IEnumerable<dynamic>> GetByDateAsync(DateTime from, DateTime to);
        Task<IEnumerable<dynamic>> SaveAsync(ManualPrintRequest request, string reason);
    }
}