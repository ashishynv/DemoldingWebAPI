using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ReasonCodeRepository : IReasonCodeRepository
    {
        private readonly AppDbContext _context;

        public ReasonCodeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReasonCodeDto>> GetAllAsync()
        {
            return await _context.ReasonCodes
                .Select(r => new ReasonCodeDto
                {
                    ReasonCode = r.Code,
                    Description = r.Description,
                    IsActive = r.IsActive,
                    Rejection_marking_Requirement = r.Rejection_marking_Requirement,
                    Max_Touch = r.Max_Touch,
                    ERPReasonCode = r.ERPReasonCode
                })
                .OrderByDescending(r => r.ReasonCode)
                .ToListAsync();
        }

        public async Task<ReasonCodeDto?> GetByCodeAsync(string reasonCode)
        {
            var reason = await _context.ReasonCodes
                .FirstOrDefaultAsync(r => r.Code == reasonCode);

            if (reason == null)
                return null;

            return new ReasonCodeDto
            {
                ReasonCode = reason.Code,
                Description = reason.Description,
                IsActive = reason.IsActive,
                Rejection_marking_Requirement = reason.Rejection_marking_Requirement,
                Max_Touch = reason.Max_Touch,
                ERPReasonCode = reason.ERPReasonCode
            };
        }

        public async Task<(bool Success, string Message)> SaveAsync(ReasonCodeDto reason)
        {
            try
            {
                var existing = await _context.ReasonCodes
                    .FirstOrDefaultAsync(r => r.Code == reason.ReasonCode);

                if (existing != null)
                {
                    existing.Description = reason.Description;
                    existing.IsActive = reason.IsActive;
                    existing.Rejection_marking_Requirement = reason.Rejection_marking_Requirement;
                    existing.Max_Touch = reason.Max_Touch ?? 0;
                    existing.ERPReasonCode = reason.ERPReasonCode;
                }
                else
                {
                    var entity = new ReasonCode
                    {
                        Code = reason.ReasonCode,
                        Description = reason.Description,
                        IsActive = reason.IsActive,
                        Rejection_marking_Requirement = reason.Rejection_marking_Requirement,
                        Max_Touch = reason.Max_Touch ?? 0,
                        ERPReasonCode = reason.ERPReasonCode
                    };

                    await _context.ReasonCodes.AddAsync(entity);
                }

                await _context.SaveChangesAsync();
                return (true, "Reason code saved successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<int> DeleteAsync(string reasonCode)
        {
            var reason = await _context.ReasonCodes
                .FirstOrDefaultAsync(r => r.Code == reasonCode);

            if (reason == null)
                return 0;

            _context.ReasonCodes.Remove(reason);
            return await _context.SaveChangesAsync();
        }
    }
}