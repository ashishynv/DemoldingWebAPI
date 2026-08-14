using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IMachineRepository
    {
        Task<IEnumerable<MachineDto>> GetAllAsync();
        Task<MachineDto?> GetByRowIdAsync(decimal rowId);  // ✅ long → decimal
        Task<(bool Success, string Message)> CreateAsync(MachineDto machine, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(MachineDto machine, string createdBy);
        Task<int> DeleteAsync(decimal rowId);  // ✅ long → decimal
    }
}