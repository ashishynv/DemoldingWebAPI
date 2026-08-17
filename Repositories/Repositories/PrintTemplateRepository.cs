using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class PrintTemplateRepository : IPrintTemplateRepository
    {
        private readonly AppDbContext _context;

        public PrintTemplateRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PrintTemplateDto>> GetAllAsync()
        {
            return await _context.PrintTemplates
                .Select(t => new PrintTemplateDto
                {
                    RowID = t.RowID,
                    PrnName = t.PrnName,
                    prnFile = t.prnFile,
                    IsActive = t.IsActive
                })
                .OrderBy(t => t.PrnName)
                .ToListAsync();
        }

        public async Task<PrintTemplateDto?> GetByIdAsync(int id)
        {
            var template = await _context.PrintTemplates
                .FirstOrDefaultAsync(t => t.RowID == id);

            if (template == null)
                return null;

            return new PrintTemplateDto
            {
                RowID = template.RowID,
                PrnName = template.PrnName,
                prnFile = template.prnFile,
                IsActive = template.IsActive
            };
        }

        public async Task<PrintTemplateDto?> GetByNameAsync(string name)
        {
            var template = await _context.PrintTemplates
                .FirstOrDefaultAsync(t => t.PrnName == name);

            if (template == null)
                return null;

            return new PrintTemplateDto
            {
                RowID = template.RowID,
                PrnName = template.PrnName,
                prnFile = template.prnFile,
                IsActive = template.IsActive
            };
        }

        public async Task<(bool Success, string Message)> CreateAsync(PrintTemplateDto template, string createdBy)
        {
            try
            {
                var existing = await _context.PrintTemplates
                    .FirstOrDefaultAsync(t => t.PrnName == template.PrnName);

                if (existing != null)
                    return (false, $"Template '{template.PrnName}' already exists.");

                var entity = new PrintTemplate
                {
                    PrnName = template.PrnName,
                    prnFile = template.prnFile,
                    IsActive = template.IsActive,
                    Created = DateTime.Now,
                    CreatedBy = createdBy,
                    Modified = DateTime.Now,
                    ModifiedBy = createdBy
                };

                await _context.PrintTemplates.AddAsync(entity);
                await _context.SaveChangesAsync();

                return (true, "Print Template created successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(PrintTemplateDto template, string modifiedBy)
        {
            try
            {
                var existing = await _context.PrintTemplates
                    .FirstOrDefaultAsync(t => t.RowID == template.RowID);

                if (existing == null)
                    return (false, "Template not found.");

                existing.PrnName = template.PrnName;
                existing.prnFile = template.prnFile;
                existing.IsActive = template.IsActive;
                existing.Modified = DateTime.Now;
                existing.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();
                return (true, "Print Template updated successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            var template = await _context.PrintTemplates
                .FirstOrDefaultAsync(t => t.RowID == id);

            if (template == null)
                return 0;

            _context.PrintTemplates.Remove(template);
            return await _context.SaveChangesAsync();
        }
    }
}