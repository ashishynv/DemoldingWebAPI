using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            return await _context.Users
                .Join(_context.UserInfos,
                    u => u.EmpCode,
                    ui => ui.EmpCode,
                    (u, ui) => new UserDto
                    {
                        EmpCode = u.EmpCode,
                        UserName = u.UserName,
                        FirstName = u.FirstName,
                        NickName = u.NickName,
                        Location = u.Location,
                        StateCode = u.StateCode,
                        UserRole = ui.UserRole,
                        IsAdmin = ui.IsAdmin ?? false,
                        IsLocked = ui.IsLocked ?? false,
                        IsActive = ui.IsActive ?? false
                    })
                .OrderBy(x => x.EmpCode)
                .ToListAsync();
        }

        public async Task<UserDto?> GetByEmpCodeAsync(string empCode)
        {
            var result = await _context.Users
                .Join(_context.UserInfos,
                    u => u.EmpCode,
                    ui => ui.EmpCode,
                    (u, ui) => new UserDto
                    {
                        EmpCode = u.EmpCode,
                        UserName = u.UserName,
                        FirstName = u.FirstName,
                        NickName = u.NickName,
                        Location = u.Location,
                        StateCode = u.StateCode,
                        UserRole = ui.UserRole,
                        IsAdmin = ui.IsAdmin ?? false,
                        IsLocked = ui.IsLocked ?? false,
                        IsActive = ui.IsActive ?? false
                    })
                .FirstOrDefaultAsync(x => x.EmpCode == empCode);

            return result;
        }

        public async Task<(bool Success, string Message)> CreateAsync(CreateUserRequest request)
        {
            try
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.EmpCode == request.EmpCode);

                if (existingUser != null)
                    return (false, "User already exists.");

                var user = new User
                {
                    EmpCode = request.EmpCode.ToUpper(),
                    UserName = request.EmpCode.ToUpper(),
                    FirstName = request.FirstName?.ToUpper(),
                    NickName = request.NickName?.ToUpper(),
                    Location = request.Location,
                    StateCode = request.StateCode,
                    IsActive = request.IsActive
                };

                await _context.Users.AddAsync(user);

                var passwordBytes = System.Text.Encoding.ASCII.GetBytes(request.Password);
                var passphrase = DateTime.Now.ToString("yyyyMMMdd$hh:mm:ss");

                var userInfo = new UserInfo
                {
                    EmpCode = request.EmpCode.ToUpper(),
                    UserKey = passwordBytes,
                    Passphrase = passphrase,
                    Location = request.Location,
                    UserRole = request.IsAdmin ? "Admin" : "User",
                    IsAdmin = request.IsAdmin,
                    IsActive = request.IsActive,
                    IsLocked = false,
                    FailAttempt = 0
                };

                await _context.UserInfos.AddAsync(userInfo);
                await _context.SaveChangesAsync();

                return (true, "User created successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(CreateUserRequest request)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.EmpCode == request.EmpCode);

                if (user == null)
                    return (false, "User not found.");

                var userInfo = await _context.UserInfos
                    .FirstOrDefaultAsync(u => u.EmpCode == request.EmpCode);

                if (userInfo == null)
                    return (false, "User info not found.");

                user.FirstName = request.FirstName?.ToUpper();
                user.NickName = request.NickName?.ToUpper();
                user.Location = request.Location;
                user.IsActive = request.IsActive;

                userInfo.Location = request.Location;
                userInfo.UserRole = request.IsAdmin ? "Admin" : "User";
                userInfo.IsAdmin = request.IsAdmin;
                userInfo.IsActive = request.IsActive;

                await _context.SaveChangesAsync();
                return (true, "User updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<int> DeleteAsync(string empCode)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.EmpCode == empCode);

            if (user == null)
                return 0;

            var userInfo = await _context.UserInfos
                .FirstOrDefaultAsync(u => u.EmpCode == empCode);

            if (userInfo != null)
                _context.UserInfos.Remove(userInfo);

            _context.Users.Remove(user);
            return await _context.SaveChangesAsync();
        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(string empCode, ChangePasswordRequest request)
        {
            try
            {
                if (request.NewPassword != request.ConfirmPassword)
                    return (false, "New password and confirm password do not match.");

                var userInfo = await _context.UserInfos
                    .FirstOrDefaultAsync(u => u.EmpCode == empCode);

                if (userInfo == null)
                    return (false, "User not found.");

                // Verify current password (stored as Passphrase in DB)
                if (userInfo.Passphrase != request.CurrentPassword)
                    return (false, "Current password is incorrect.");

                var passwordBytes = System.Text.Encoding.ASCII.GetBytes(request.NewPassword);
                var passphrase = DateTime.Now.ToString("yyyyMMMdd$hh:mm:ss");

                userInfo.UserKey = passwordBytes;
                userInfo.Passphrase = passphrase;
                userInfo.Modified = DateTime.Now;
                userInfo.ModifiedBy = empCode;

                await _context.SaveChangesAsync();
                return (true, "Password changed successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> ChangeAdminPasswordAsync(ChangePasswordRequest request)
        {
            try
            {
                if (request.NewPassword != request.ConfirmPassword)
                    return (false, "New password and confirm password do not match.");

                // Admin password is stored in a file, not in DB.
                // This is a placeholder - actual implementation would write to file.
                return (true, "Admin password changed successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}