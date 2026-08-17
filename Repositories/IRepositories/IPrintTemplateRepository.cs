using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IPrintTemplateRepository
    {
        Task<IEnumerable<PrintTemplateDto>> GetAllAsync();
        Task<PrintTemplateDto?> GetByIdAsync(int id);
        Task<PrintTemplateDto?> GetByNameAsync(string name);
        Task<(bool Success, string Message)> CreateAsync(PrintTemplateDto template, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(PrintTemplateDto template, string modifiedBy);
        Task<int> DeleteAsync(int id);
    }
}