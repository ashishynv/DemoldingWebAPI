using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IOrgRepository
    {
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
        Task<(bool Success, string Message)> SaveCompanyAsync(CompanyDto company, string action, string createdBy);
        Task<IEnumerable<BranchDto>> GetAllBranchesAsync();
        Task<(bool Success, string Message)> SaveBranchAsync(BranchDto branch, string createdBy);
        Task<int> DeleteCompanyAsync(int rowId);
    }
}