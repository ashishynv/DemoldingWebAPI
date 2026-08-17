using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class EntityMasterRepository : IEntityMasterRepository
    {
        private readonly AppDbContext _context;

        public EntityMasterRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EntityMasterDto>> GetAllAsync()
        {
            return await _context.EntityMasters
                .Select(e => new EntityMasterDto
                {
                    RowID = e.RowID,
                    EntityCode = e.EntityCode,
                    EntityName = e.EntityName,
                    EntityType = e.EntityType,
                    IsActive = e.IsActive
                })
                .OrderBy(e => e.EntityType)
                .ThenBy(e => e.EntityCode)
                .ToListAsync();
        }

        public async Task<EntityMasterDto?> GetByIdAsync(int id)
        {
            var entity = await _context.EntityMasters
                .FirstOrDefaultAsync(e => e.RowID == id);

            if (entity == null)
                return null;

            return new EntityMasterDto
            {
                RowID = entity.RowID,
                EntityCode = entity.EntityCode,
                EntityName = entity.EntityName,
                EntityType = entity.EntityType,
                IsActive = entity.IsActive
            };
        }

        public async Task<EntityMasterDto?> GetByCodeAsync(string entityCode)
        {
            var entity = await _context.EntityMasters
                .FirstOrDefaultAsync(e => e.EntityCode == entityCode);

            if (entity == null)
                return null;

            return new EntityMasterDto
            {
                RowID = entity.RowID,
                EntityCode = entity.EntityCode,
                EntityName = entity.EntityName,
                EntityType = entity.EntityType,
                IsActive = entity.IsActive
            };
        }

        public async Task<IEnumerable<EntityMasterDto>> GetByTypeAsync(string entityType)
        {
            return await _context.EntityMasters
                .Where(e => e.EntityType.ToLower() == entityType.ToLower())
                .Select(e => new EntityMasterDto
                {
                    RowID = e.RowID,
                    EntityCode = e.EntityCode,
                    EntityName = e.EntityName,
                    EntityType = e.EntityType,
                    IsActive = e.IsActive
                })
                .OrderBy(e => e.EntityCode)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> CreateAsync(EntityMasterDto entity, string createdBy)
        {
            try
            {
                var existing = await _context.EntityMasters
                    .FirstOrDefaultAsync(e => e.EntityCode == entity.EntityCode && e.EntityType == entity.EntityType);

                if (existing != null)
                    return (false, $"Entity with code '{entity.EntityCode}' already exists in type '{entity.EntityType}'.");

                var newEntity = new EntityMaster
                {
                    EntityCode = entity.EntityCode.ToUpper(),
                    EntityName = entity.EntityName.ToUpper(),
                    EntityType = entity.EntityType.ToUpper(),
                    IsActive = entity.IsActive,
                    Created = DateTime.Now,
                    CreatedBy = createdBy,
                    Modified = DateTime.Now,
                    ModifiedBy = createdBy
                };

                await _context.EntityMasters.AddAsync(newEntity);
                await _context.SaveChangesAsync();

                return (true, "Entity created successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(EntityMasterDto entity, string modifiedBy)
        {
            try
            {
                var existing = await _context.EntityMasters
                    .FirstOrDefaultAsync(e => e.RowID == entity.RowID);

                if (existing == null)
                    return (false, "Entity not found.");

                existing.EntityName = entity.EntityName.ToUpper();
                existing.IsActive = entity.IsActive;
                existing.Modified = DateTime.Now;
                existing.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();
                return (true, "Entity updated successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.EntityMasters
                .FirstOrDefaultAsync(e => e.RowID == id);

            if (entity == null)
                return 0;

            _context.EntityMasters.Remove(entity);
            return await _context.SaveChangesAsync();
        }
    }
}