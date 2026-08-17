using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ERPCodeMappingRepository : IERPCodeMappingRepository
    {
        private readonly AppDbContext _context;

        public ERPCodeMappingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ERPCodeMappingDto>> GetAllAsync()
        {
            return await _context.ERPCodeMappings
                .Select(m => new ERPCodeMappingDto
                {
                    RowID = m.RowID,
                    CustomerPartNo = m.CustomerPartNo,
                    ERPItemCode = m.ERPItemCode,
                    ItemName = m.ItemName,
                    IsActive = m.IsActive
                })
                .OrderBy(m => m.CustomerPartNo)
                .ToListAsync();
        }

        public async Task<ERPCodeMappingDto?> GetByIdAsync(int id)
        {
            var mapping = await _context.ERPCodeMappings
                .FirstOrDefaultAsync(m => m.RowID == id);

            if (mapping == null)
                return null;

            return new ERPCodeMappingDto
            {
                RowID = mapping.RowID,
                CustomerPartNo = mapping.CustomerPartNo,
                ERPItemCode = mapping.ERPItemCode,
                ItemName = mapping.ItemName,
                IsActive = mapping.IsActive
            };
        }

        public async Task<ERPCodeMappingDto?> GetByCustomerPartNoAsync(string customerPartNo)
        {
            var mapping = await _context.ERPCodeMappings
                .FirstOrDefaultAsync(m => m.CustomerPartNo == customerPartNo);

            if (mapping == null)
                return null;

            return new ERPCodeMappingDto
            {
                RowID = mapping.RowID,
                CustomerPartNo = mapping.CustomerPartNo,
                ERPItemCode = mapping.ERPItemCode,
                ItemName = mapping.ItemName,
                IsActive = mapping.IsActive
            };
        }

        public async Task<ERPCodeMappingDto?> GetByERPCodeAsync(string erpCode)
        {
            var mapping = await _context.ERPCodeMappings
                .FirstOrDefaultAsync(m => m.ERPItemCode == erpCode);

            if (mapping == null)
                return null;

            return new ERPCodeMappingDto
            {
                RowID = mapping.RowID,
                CustomerPartNo = mapping.CustomerPartNo,
                ERPItemCode = mapping.ERPItemCode,
                ItemName = mapping.ItemName,
                IsActive = mapping.IsActive
            };
        }

        public async Task<(bool Success, string Message)> CreateAsync(ERPCodeMappingDto mapping, string createdBy)
        {
            try
            {
                var existing = await _context.ERPCodeMappings
                    .FirstOrDefaultAsync(m => m.CustomerPartNo == mapping.CustomerPartNo);

                if (existing != null)
                    return (false, $"Mapping for Customer Part No '{mapping.CustomerPartNo}' already exists.");

                var entity = new ERPCodeMapping
                {
                    CustomerPartNo = mapping.CustomerPartNo.ToUpper(),
                    ERPItemCode = mapping.ERPItemCode.ToUpper(),
                    ItemName = mapping.ItemName.ToUpper(),
                    IsActive = mapping.IsActive,
                    Created = DateTime.Now,
                    CreatedBy = createdBy,
                    Modified = DateTime.Now,
                    ModifiedBy = createdBy
                };

                await _context.ERPCodeMappings.AddAsync(entity);
                await _context.SaveChangesAsync();

                return (true, "ERP Code Mapping created successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(ERPCodeMappingDto mapping, string modifiedBy)
        {
            try
            {
                var existing = await _context.ERPCodeMappings
                    .FirstOrDefaultAsync(m => m.RowID == mapping.RowID);

                if (existing == null)
                    return (false, "Mapping not found.");

                existing.ERPItemCode = mapping.ERPItemCode.ToUpper();
                existing.ItemName = mapping.ItemName.ToUpper();
                existing.IsActive = mapping.IsActive;
                existing.Modified = DateTime.Now;
                existing.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();
                return (true, "ERP Code Mapping updated successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var mapping = await _context.ERPCodeMappings
                .FirstOrDefaultAsync(m => m.RowID == id);

            if (mapping == null)
                return 0;

            _context.ERPCodeMappings.Remove(mapping);
            return await _context.SaveChangesAsync();
        }
    }
}