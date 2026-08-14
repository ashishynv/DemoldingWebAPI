using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IShiftRepository
    {
        Task<IEnumerable<ShiftDto>> GetAllAsync();
        Task<ShiftDto?> GetByRowIdAsync(int rowId);
        Task<(bool Success, string Message)> CreateAsync(ShiftDto shift, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(int rowId, ShiftDto shift, string createdBy);
        Task<int> DeleteAsync(int rowId);
    }
}