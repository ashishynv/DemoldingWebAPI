using DemoldingWebAPI.Models;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByEmpCodeAsync(string empCode);
        Task<(bool Success, string Message)> CreateAsync(CreateUserRequest request);
        Task<(bool Success, string Message)> UpdateAsync(CreateUserRequest request);
        Task<int> DeleteAsync(string empCode);
    }
}