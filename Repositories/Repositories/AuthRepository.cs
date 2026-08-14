using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models.Common;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AuthResult?> ValidateUserAsync(string empCode)
        {
            var userInfo = await _context.UserInfos
                .FirstOrDefaultAsync(u => u.EmpCode == empCode && u.IsActive == true);

            if (userInfo == null)
                return null;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.EmpCode == empCode);

            var company = await _context.Companies.FirstOrDefaultAsync();

            return new AuthResult
            {
                EmpCode = userInfo.EmpCode,
                PWD = userInfo.Passphrase,
                Display = user?.NickName ?? userInfo.EmpCode,
                CompanyName = company?.CompanyName ?? string.Empty,
                IsAdmin = userInfo.IsAdmin ?? false,
                UserRole = userInfo.UserRole ?? "Operator"
            };
        }
    }
}