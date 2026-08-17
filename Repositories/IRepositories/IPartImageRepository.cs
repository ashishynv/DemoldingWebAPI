using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IPartImageRepository
    {
        Task<PartImageDto?> GetByERPCodeAsync(string erpCode);
        Task<(bool Success, string Message)> UploadAsync(PartImageDto image, string createdBy);
        Task<(bool Success, string Message)> UpdateAsync(PartImageDto image, string modifiedBy);
        Task<int> DeleteAsync(string erpCode);
        Task<(bool Success, string Message)> SaveMarkingAsync(PartMarkSelectionDto selection);
        Task<IEnumerable<PartMarkSelectionDto>> GetMarkingsAsync(string erpCode);
        Task<int> DeleteMarkingAsync(string erpCode, string selectionCode);
    }
}