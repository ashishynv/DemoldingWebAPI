using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IBC365AgentRepository
    {
        Task<IEnumerable<BC365AgentDto>> GetAllAsync();
        Task<BC365AgentDto?> GetByIdAsync(int id);
        Task<(bool Success, string Message)> CreateAsync(BC365AgentDto agent, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(BC365AgentDto agent, string modifiedBy);
        Task<int> DeleteAsync(int id);
        Task<string> ExecuteAsync(int id);
    }
}