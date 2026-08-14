using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IReasonCodeRepository
    {
        Task<IEnumerable<ReasonCodeDto>> GetAllAsync();
        Task<ReasonCodeDto?> GetByCodeAsync(string reasonCode);
        Task<(bool Success, string Message)> SaveAsync(ReasonCodeDto reason);
        Task<int> DeleteAsync(string reasonCode);
    }
}