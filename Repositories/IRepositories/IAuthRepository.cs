using DemoldingWebAPI.Models.Common;

namespace DemoldingWebAPI.Repositories.IRepositories
{
    public interface IAuthRepository
    {
        Task<AuthResult?> ValidateUserAsync(string empCode);
    }
}