using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ShiftRepository : IShiftRepository
    {
        private readonly AppDbContext _context;

        public ShiftRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShiftDto>> GetAllAsync()
        {
            return await _context.Shifts
                .Select(s => new ShiftDto
                {
                    RowID = s.RowID,
                    ShiftCode = s.ShiftCode,
                    ShiftName = s.ShiftName,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    TotalHrs = s.TotalHrs,
                    TotalMins = s.TotalMins,
                    ActualRunningTime = s.ActualRunningTime,
                    EffClr1 = s.EffClr1,
                    EffClr2 = s.EffClr2,
                    EffClr3 = s.EffClr3,
                    IsActive = s.IsActive,
                    BufferMinutes = s.BufferMinutes,
                    ShiftTotalSeconds = s.ShiftTotalSeconds
                })
                .OrderBy(s => s.ShiftCode)
                .ToListAsync();
        }
        public async Task<ShiftDto?> GetByRowIdAsync(int rowId)
        {
            var shift = await _context.Shifts
                .FirstOrDefaultAsync(s => s.RowID == rowId);

            if (shift == null)
                return null;

            return new ShiftDto
            {
                RowID = shift.RowID,
                ShiftCode = shift.ShiftCode,
                ShiftName = shift.ShiftName,
                StartTime = shift.StartTime,
                EndTime = shift.EndTime,
                TotalHrs = shift.TotalHrs,
                TotalMins = shift.TotalMins,
                ActualRunningTime = shift.ActualRunningTime,
                EffClr1 = shift.EffClr1,
                EffClr2 = shift.EffClr2,
                EffClr3 = shift.EffClr3,
                IsActive = shift.IsActive
            };
        }

        //public async Task<(bool Success, string Message)> CreateAsync(ShiftDto shift, string createdBy)
        //{
        //    try
        //    {
        //        var totalMins = (int)((shift.EndTime ?? DateTime.Now) - (shift.StartTime ?? DateTime.Now)).TotalMinutes;

        //        var entity = new Shift
        //        {
        //            ShiftCode = shift.ShiftCode,
        //            ShiftName = shift.ShiftName,
        //            StartTime = shift.StartTime,
        //            EndTime = shift.EndTime,
        //            TotalHrs = shift.TotalHrs ?? (decimal)totalMins / 60,
        //            TotalMins = totalMins,
        //            ActualRunningTime = shift.ActualRunningTime ?? totalMins,
        //            EffClr1 = shift.EffClr1 ?? 0,
        //            EffClr2 = shift.EffClr2 ?? 0,
        //            EffClr3 = shift.EffClr3 ?? 0,
        //            IsActive = shift.IsActive
        //        };

        //        await _context.Shifts.AddAsync(entity);
        //        await _context.SaveChangesAsync();
        //        return (true, "Shift created successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        var detail = ex.InnerException?.Message ?? ex.Message;
        //        return (false, $"Error: {detail}");
        //    }
        //}

        public async Task<(bool Success, string Message)> CreateAsync(ShiftDto shift, string createdBy)
        {
            try
            {
                decimal totalMins = 0;
                if (shift.StartTime.HasValue && shift.EndTime.HasValue)
                {
                    totalMins = (decimal)(shift.EndTime.Value - shift.StartTime.Value).TotalMinutes;
                }

                var entity = new Shift
                {
                    // RowID will be auto-generated
                    ShiftCode = shift.ShiftCode,
                    ShiftName = shift.ShiftName,
                    StartTime = shift.StartTime,
                    EndTime = shift.EndTime,
                    TotalHrs = shift.TotalHrs ?? totalMins / 60,
                    TotalMins = totalMins,
                    ActualRunningTime = shift.ActualRunningTime ?? totalMins,
                    EffClr1 = shift.EffClr1 ?? 0,
                    EffClr2 = shift.EffClr2 ?? 0,
                    EffClr3 = shift.EffClr3 ?? 0,
                    IsActive = shift.IsActive ?? 1,
                    BufferMinutes = shift.BufferMinutes ?? 0,
                    ShiftTotalSeconds = shift.ShiftTotalSeconds ?? 0,
                    Created = DateTime.Now,
                    CreatedBy = createdBy,
                    Modified = DateTime.Now,
                    ModifiedBy = createdBy
                };

                await _context.Shifts.AddAsync(entity);
                await _context.SaveChangesAsync();
                return (true, "Shift created successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }        //public async Task<(bool Success, string Message)> UpdateAsync(int rowId, ShiftDto shift, string createdBy)
        //{
        //    try
        //    {
        //        var entity = await _context.Shifts
        //            .FirstOrDefaultAsync(s => s.RowID == rowId);

        //        if (entity == null)
        //            return (false, "Shift not found.");

        //        var totalMins = (int)((shift.EndTime ?? DateTime.Now) - (shift.StartTime ?? DateTime.Now)).TotalMinutes;

        //        entity.ShiftCode = shift.ShiftCode;
        //        entity.ShiftName = shift.ShiftName;
        //        entity.StartTime = shift.StartTime;
        //        entity.EndTime = shift.EndTime;
        //        entity.TotalHrs = shift.TotalHrs ?? (decimal)totalMins / 60;
        //        entity.TotalMins = totalMins;
        //        entity.ActualRunningTime = shift.ActualRunningTime ?? totalMins;
        //        entity.EffClr1 = shift.EffClr1 ?? 0;
        //        entity.EffClr2 = shift.EffClr2 ?? 0;
        //        entity.EffClr3 = shift.EffClr3 ?? 0;
        //        entity.IsActive = shift.IsActive;

        //        await _context.SaveChangesAsync();
        //        return (true, "Shift updated successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return (false, $"Error: {ex.Message}");
        //    }
        //}

        public async Task<(bool Success, string Message)> UpdateAsync(int rowId, ShiftDto shift, string modifiedBy)
        {
            try
            {
                var entity = await _context.Shifts
                    .FirstOrDefaultAsync(s => s.RowID == rowId);

                if (entity == null)
                    return (false, "Shift not found.");

                // Calculate total minutes
                decimal totalMins = 0;
                if (shift.StartTime.HasValue && shift.EndTime.HasValue)
                {
                    totalMins = (decimal)(shift.EndTime.Value - shift.StartTime.Value).TotalMinutes;
                }

                entity.ShiftCode = shift.ShiftCode;
                entity.ShiftName = shift.ShiftName;
                entity.StartTime = shift.StartTime;
                entity.EndTime = shift.EndTime;
                entity.TotalHrs = shift.TotalHrs ?? totalMins / 60;
                entity.TotalMins = totalMins;
                entity.ActualRunningTime = shift.ActualRunningTime ?? totalMins;
                entity.EffClr1 = shift.EffClr1 ?? 0;
                entity.EffClr2 = shift.EffClr2 ?? 0;
                entity.EffClr3 = shift.EffClr3 ?? 0;
                entity.IsActive = shift.IsActive ?? 1;
                entity.BufferMinutes = shift.BufferMinutes ?? 0;
                entity.ShiftTotalSeconds = shift.ShiftTotalSeconds ?? 0;

                // Update audit fields
                entity.Modified = DateTime.Now;
                entity.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();
                return (true, "Shift updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }
        public async Task<int> DeleteAsync(int rowId)
        {
            var shift = await _context.Shifts
                .FirstOrDefaultAsync(s => s.RowID == rowId);

            if (shift == null)
                return 0;

            _context.Shifts.Remove(shift);
            return await _context.SaveChangesAsync();
        }
    }
}