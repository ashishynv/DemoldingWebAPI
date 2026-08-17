using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class OrgRepository : IOrgRepository
    {
        private readonly AppDbContext _context;

        public OrgRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            return await _context.Companies
                .Select(c => new CompanyDto
                {
                    RowID = c.RowID,
                    CompanyName = c.CompanyName,
                    AddressLine1 = c.AddressLine1,
                    AddressLine2 = c.AddressLine2,
                    AddressLine3 = c.AddressLine3,
                    GSTNo = c.GSTNo,
                    PAN = c.PAN,
                    State = c.State,
                    IsActive = c.IsActive
                })
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> SaveCompanyAsync(CompanyDto company, string action, string createdBy)
        {
            try
            {
                if (action == "Insert")
                {
                    var entity = new Company
                    {
                        CompanyName = company.CompanyName,
                        AddressLine1 = company.AddressLine1,
                        AddressLine2 = company.AddressLine2,
                        AddressLine3 = company.AddressLine3,
                        GSTNo = company.GSTNo,
                        PAN = company.PAN,
                        State = company.State,
                        IsActive = company.IsActive
                    };

                    await _context.Companies.AddAsync(entity);
                }
                else
                {
                    var entity = await _context.Companies
                        .FirstOrDefaultAsync(c => c.RowID == company.RowID);

                    if (entity == null)
                        return (false, "Company not found.");

                    entity.CompanyName = company.CompanyName;
                    entity.AddressLine1 = company.AddressLine1;
                    entity.AddressLine2 = company.AddressLine2;
                    entity.AddressLine3 = company.AddressLine3;
                    entity.GSTNo = company.GSTNo;
                    entity.PAN = company.PAN;
                    entity.State = company.State;
                    entity.IsActive = company.IsActive;
                }

                await _context.SaveChangesAsync();
                return (true, "Company saved successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<IEnumerable<BranchDto>> GetAllBranchesAsync()
        {
            return await _context.Branches
                .Select(b => new BranchDto
                {
                    RowID = b.RowID,
                    CompanyID = (int)b.CompanyID,
                    BranchName = b.BranchName,
                    AddressLine1 = b.AddressLine1,
                    AddressLine2 = b.AddressLine2,
                    AddressLine3 = b.AddressLine3,
                    GSTNo = b.GSTNo,
                    PAN = b.PAN,
                    State = b.State,
                    LocationName = b.LocationName,
                    IsActive = b.IsActive,
                    CrawlingApplicationTimer = b.CrawlingApplicationTimer
                })
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> SaveBranchAsync(BranchDto branch, string createdBy)
        {
            try
            {
                var entity = new Branch
                {
                    CompanyID = branch.CompanyID,
                    BranchName = branch.BranchName,
                    AddressLine1 = branch.AddressLine1,
                    AddressLine2 = branch.AddressLine2,
                    AddressLine3 = branch.AddressLine3,
                    GSTNo = branch.GSTNo,
                    PAN = branch.PAN,
                    State = branch.State,
                    LocationName = branch.LocationName,
                    IsActive = branch.IsActive,
                    CrawlingApplicationTimer = branch.CrawlingApplicationTimer ?? 1000
                };

                await _context.Branches.AddAsync(entity);
                await _context.SaveChangesAsync();

                return (true, "Branch saved successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<int> DeleteCompanyAsync(int rowId)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.RowID == rowId);

            if (company == null)
                return 0;

            _context.Companies.Remove(company);
            return await _context.SaveChangesAsync();
        }
    }
}