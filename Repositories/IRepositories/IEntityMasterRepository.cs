using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IEntityMasterRepository
    {
        Task<IEnumerable<EntityMasterDto>> GetAllAsync();
        Task<EntityMasterDto?> GetByIdAsync(int id);
        Task<EntityMasterDto?> GetByCodeAsync(string entityCode);
        Task<IEnumerable<EntityMasterDto>> GetByTypeAsync(string entityType);
        Task<(bool Success, string Message)> CreateAsync(EntityMasterDto entity, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(EntityMasterDto entity, string modifiedBy);
        Task<int> DeleteAsync(int id);
    }
}