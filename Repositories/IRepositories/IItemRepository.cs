using DemoldingWebAPI.Models;
namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IItemRepository
    {
        Task<IEnumerable<ItemDto>> GetAllAsync();
        Task<ItemDto?> GetByRowIdAsync(decimal rowId);     
        Task<(bool Success, string Message)> CreateAsync(ItemDto item, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(ItemDto item, string createdBy);
        Task<int> DeleteAsync(decimal rowId);               
    }
}