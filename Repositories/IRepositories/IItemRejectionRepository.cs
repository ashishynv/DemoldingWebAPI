using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IItemRejectionRepository
    {
        Task<IEnumerable<ItemRejectionDto>> GetAllAsync(DateTime? from, DateTime? to);
        Task<ItemRejectionDto?> GetBySerialNoAsync(string serialNo);
        Task<IEnumerable<ItemRejectionDto>> GetByMachineAsync(string machineCode, DateTime? from, DateTime? to);
        Task<IEnumerable<ReasonCodeDto>> GetReasonCodesAsync();
        Task<(bool Success, string Message)> RejectItemAsync(ItemQCRequest request, string createdBy);
        Task<(bool Success, string Message)> AcceptItemAsync(ItemQCRequest request, string createdBy);
        Task<(bool Success, string Message)> UpdateQCStatusAsync(ItemQCRequest request, string createdBy);
    }
}