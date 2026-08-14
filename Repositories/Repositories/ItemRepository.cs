using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _context;

        public ItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ItemDto>> GetAllAsync()
        {
            return await _context.Items
                .Select(x => new ItemDto
                {
                    RowID = x.RowID,
                    ItemCode = x.ItemCode,
                    ItemName = x.ItemName,
                    ERPCode = x.ERPCode,
                    CustomerPartNumber = x.CustomerPartNumber,
                    SMCPartNo = x.SMCPartNo,
                    MoldNumber = x.MoldNumber,
                    VendorCode = x.VendorCode,
                    NickName = x.NickName,
                    ItemPrintIntervalMM = x.ItemPrintIntervalMM,
                    ItemPrintIntervalSS = x.ItemPrintIntervalSS,
                    IsActive = x.IsActive,
                    IsPrintable = x.IsPrintable,
                    FSC_Factor = x.FSC_Factor,
                    prnTemplateCode = x.prnTemplateCode,
                    QRCodeNoMethod = x.QRCodeNoMethod,
                    FBE_Unit = x.FBE_Unit,
                    Cost_PerUnit = x.Cost_PerUnit,
                    Model_Number = x.Model_Number,
                    CustomerName = x.CustomerName
                })
                .OrderBy(x => x.ItemCode)
                .ToListAsync();
        }

        public async Task<ItemDto?> GetByRowIdAsync(decimal rowId)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(x => x.RowID == rowId);

            if (item == null)
                return null;

            return new ItemDto
            {
                RowID = item.RowID,
                ItemCode = item.ItemCode,
                ItemName = item.ItemName,
                ERPCode = item.ERPCode,
                CustomerPartNumber = item.CustomerPartNumber,
                SMCPartNo = item.SMCPartNo,
                MoldNumber = item.MoldNumber,
                VendorCode = item.VendorCode,
                NickName = item.NickName,
                ItemPrintIntervalMM = item.ItemPrintIntervalMM,
                ItemPrintIntervalSS = item.ItemPrintIntervalSS,
                IsActive = item.IsActive,
                IsPrintable = item.IsPrintable,
                FSC_Factor = item.FSC_Factor,
                prnTemplateCode = item.prnTemplateCode,
                QRCodeNoMethod = item.QRCodeNoMethod,
                FBE_Unit = item.FBE_Unit,
                Cost_PerUnit = item.Cost_PerUnit,
                Model_Number = item.Model_Number,
                CustomerName = item.CustomerName
            };
        }

        public async Task<(bool Success, string Message)> CreateAsync(ItemDto item, string createdBy)
        {
            try
            {
                var entity = new Item
                {
                    ItemCode = item.ItemCode,
                    ItemName = item.ItemName,
                    ERPCode = item.ERPCode,
                    CustomerPartNumber = item.CustomerPartNumber,
                    SMCPartNo = item.SMCPartNo,
                    MoldNumber = item.MoldNumber,
                    VendorCode = item.VendorCode,
                    NickName = item.NickName,
                    ItemPrintIntervalMM = item.ItemPrintIntervalMM,
                    ItemPrintIntervalSS = item.ItemPrintIntervalSS,
                    IsActive = item.IsActive,
                    IsPrintable = item.IsPrintable,
                    FSC_Factor = item.FSC_Factor,
                    prnTemplateCode = item.prnTemplateCode,
                    QRCodeNoMethod = item.QRCodeNoMethod,
                    FBE_Unit = item.FBE_Unit,
                    Cost_PerUnit = item.Cost_PerUnit,
                    Model_Number = item.Model_Number,
                    CustomerName = item.CustomerName
                };

                await _context.Items.AddAsync(entity);
                await _context.SaveChangesAsync();
                return (true, "Item created successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(ItemDto item, string createdBy)
        {
            try
            {
                var entity = await _context.Items
                    .FirstOrDefaultAsync(x => x.RowID == item.RowID);

                if (entity == null)
                    return (false, "Item not found.");

                entity.ItemCode = item.ItemCode;
                entity.ItemName = item.ItemName;
                entity.ERPCode = item.ERPCode;
                entity.CustomerPartNumber = item.CustomerPartNumber;
                entity.SMCPartNo = item.SMCPartNo;
                entity.MoldNumber = item.MoldNumber;
                entity.VendorCode = item.VendorCode;
                entity.NickName = item.NickName;
                entity.ItemPrintIntervalMM = item.ItemPrintIntervalMM;
                entity.ItemPrintIntervalSS = item.ItemPrintIntervalSS;
                entity.IsActive = item.IsActive;
                entity.IsPrintable = item.IsPrintable;
                entity.FSC_Factor = item.FSC_Factor;
                entity.prnTemplateCode = item.prnTemplateCode;
                entity.QRCodeNoMethod = item.QRCodeNoMethod;
                entity.FBE_Unit = item.FBE_Unit;
                entity.Cost_PerUnit = item.Cost_PerUnit;
                entity.Model_Number = item.Model_Number;
                entity.CustomerName = item.CustomerName;

                await _context.SaveChangesAsync();
                return (true, "Item updated successfully.");
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return (false, $"Error: {detail}");
            }
        }

        public async Task<int> DeleteAsync(decimal rowId)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(x => x.RowID == rowId);

            if (item == null)
                return 0;

            _context.Items.Remove(item);
            return await _context.SaveChangesAsync();
        }
    }
}