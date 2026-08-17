using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IAppLogsRepository
    {
        Task<IEnumerable<AppLogDto>> GetAllAsync(string? machineCode, DateTime? from, DateTime? to);
        Task<AppLogDto?> GetByIdAsync(int id);
        Task<(bool Success, string Message)> CreateAsync(AppLogDto log);
        Task<int> DeleteAsync(int id);
    }
}