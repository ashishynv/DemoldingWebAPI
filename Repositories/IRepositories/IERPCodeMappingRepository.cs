using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IERPCodeMappingRepository
    {
        Task<IEnumerable<ERPCodeMappingDto>> GetAllAsync();
        Task<ERPCodeMappingDto?> GetByIdAsync(int id);
        Task<ERPCodeMappingDto?> GetByCustomerPartNoAsync(string customerPartNo);
        Task<ERPCodeMappingDto?> GetByERPCodeAsync(string erpCode);
        Task<(bool Success, string Message)> CreateAsync(ERPCodeMappingDto mapping, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(ERPCodeMappingDto mapping, string modifiedBy);
        Task<int> DeleteAsync(int id);
    }
}