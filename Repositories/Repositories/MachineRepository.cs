using DemoldingWebAPI.Data;
using DemoldingWebAPI.Models;
using DemoldingWebAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Repositories.Repositories
{
    public class MachineRepository : IMachineRepository
    {
        private readonly AppDbContext _context;

        public MachineRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MachineDto>> GetAllAsync()
        {
            return await _context.Machines
                .Select(x => new MachineDto
                {
                    RowId = x.RowId,
                    CompID = x.CompID,
                    BranchID = x.BranchID,
                    PlantID = x.PlantID,
                    MachineCode = x.MachineCode,
                    TagName = x.TagName,
                    TagDtType = x.TagDtType,
                    PLC_IP_Address = x.PLC_IP_Address,
                    PLC_Comm_Tag = x.PLC_Comm_Tag,
                    PLC_Comm_TagDtType = x.PLC_Comm_TagDtType,
                    Machine_Prn_Type = x.Machine_Prn_Type,
                    IsPrintable = x.IsPrintable,
                    ItemPrintIntervalMM = x.ItemPrintIntervalMM,
                    ItemPrintIntervalSS = x.ItemPrintIntervalSS,
                    MAC_Address = x.MAC_Address,
                    IsActive = x.IsActive,
                    CrawlingMachineName = x.CrawlingMachineName,
                    CarrierNos = x.CarrierNos,
                    CycleTime = x.CycleTime,
                    Conv_Run_StatusTag = x.Conv_Run_StatusTag,
                    Conv_FirstStopSecond = x.Conv_FirstStopSecond,
                    ConveryStop_ProcessActivate = x.ConveryStop_ProcessActivate,
                    Printer1 = x.Printer1,
                    Printer2 = x.Printer2,
                    BC356AgentActive = x.BC356AgentActive,
                    ERP_LocationCode = x.ERP_LocationCode,
                    RejectionMachineUserName = x.RejectionMachineUserName,
                    Rejection_Allows_Days = x.Rejection_Allows_Days
                })
                .OrderBy(x => x.MachineCode)
                .ToListAsync();
        }

        public async Task<MachineDto?> GetByRowIdAsync(decimal rowId)
        {
            var machine = await _context.Machines
                .FirstOrDefaultAsync(x => x.RowId == rowId);

            if (machine == null)
                return null;

            return new MachineDto
            {
                RowId = machine.RowId,
                CompID = machine.CompID,
                BranchID = machine.BranchID,
                PlantID = machine.PlantID,
                MachineCode = machine.MachineCode,
                TagName = machine.TagName,
                TagDtType = machine.TagDtType,
                PLC_IP_Address = machine.PLC_IP_Address,
                PLC_Comm_Tag = machine.PLC_Comm_Tag,
                PLC_Comm_TagDtType = machine.PLC_Comm_TagDtType,
                Machine_Prn_Type = machine.Machine_Prn_Type,
                IsPrintable = machine.IsPrintable,
                ItemPrintIntervalMM = machine.ItemPrintIntervalMM,
                ItemPrintIntervalSS = machine.ItemPrintIntervalSS,
                MAC_Address = machine.MAC_Address,
                IsActive = machine.IsActive,
                CrawlingMachineName = machine.CrawlingMachineName,
                CarrierNos = machine.CarrierNos,
                CycleTime = machine.CycleTime,
                Conv_Run_StatusTag = machine.Conv_Run_StatusTag,
                Conv_FirstStopSecond = machine.Conv_FirstStopSecond,
                ConveryStop_ProcessActivate = machine.ConveryStop_ProcessActivate,
                Printer1 = machine.Printer1,
                Printer2 = machine.Printer2,
                BC356AgentActive = machine.BC356AgentActive,
                ERP_LocationCode = machine.ERP_LocationCode,
                RejectionMachineUserName = machine.RejectionMachineUserName,
                Rejection_Allows_Days = machine.Rejection_Allows_Days
            };
        }

        public async Task<(bool Success, string Message)> CreateAsync(MachineDto machine, string createdBy)
        {
            try
            {
                var entity = new CorMachine
                {
                    CompID = machine.CompID,
                    BranchID = machine.BranchID,
                    PlantID = machine.PlantID,
                    MachineCode = machine.MachineCode,
                    TagName = machine.TagName,
                    TagDtType = machine.TagDtType,
                    PLC_IP_Address = machine.PLC_IP_Address,
                    PLC_Comm_Tag = machine.PLC_Comm_Tag,
                    PLC_Comm_TagDtType = machine.PLC_Comm_TagDtType,
                    Machine_Prn_Type = machine.Machine_Prn_Type,
                    IsPrintable = machine.IsPrintable,
                    ItemPrintIntervalMM = machine.ItemPrintIntervalMM,
                    ItemPrintIntervalSS = machine.ItemPrintIntervalSS,
                    MAC_Address = machine.MAC_Address,
                    IsActive = machine.IsActive,
                    CrawlingMachineName = machine.CrawlingMachineName,
                    CarrierNos = machine.CarrierNos,
                    CycleTime = machine.CycleTime,
                    Conv_Run_StatusTag = machine.Conv_Run_StatusTag,
                    Conv_FirstStopSecond = machine.Conv_FirstStopSecond,
                    ConveryStop_ProcessActivate = machine.ConveryStop_ProcessActivate,
                    Printer1 = machine.Printer1,
                    Printer2 = machine.Printer2,
                    BC356AgentActive = machine.BC356AgentActive,
                    ERP_LocationCode = machine.ERP_LocationCode,
                    RejectionMachineUserName = machine.RejectionMachineUserName,
                    Rejection_Allows_Days = machine.Rejection_Allows_Days
                };

                await _context.Machines.AddAsync(entity);
                await _context.SaveChangesAsync();
                return (true, "Machine created successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> UpdateAsync(MachineDto machine, string createdBy)
        {
            try
            {
                var entity = await _context.Machines
                    .FirstOrDefaultAsync(x => x.RowId == machine.RowId);

                if (entity == null)
                    return (false, "Machine not found.");

                entity.CompID = machine.CompID;
                entity.BranchID = machine.BranchID;
                entity.PlantID = machine.PlantID;
                entity.MachineCode = machine.MachineCode;
                entity.TagName = machine.TagName;
                entity.TagDtType = machine.TagDtType;
                entity.PLC_IP_Address = machine.PLC_IP_Address;
                entity.PLC_Comm_Tag = machine.PLC_Comm_Tag;
                entity.PLC_Comm_TagDtType = machine.PLC_Comm_TagDtType;
                entity.Machine_Prn_Type = machine.Machine_Prn_Type;
                entity.IsPrintable = machine.IsPrintable;
                entity.ItemPrintIntervalMM = machine.ItemPrintIntervalMM;
                entity.ItemPrintIntervalSS = machine.ItemPrintIntervalSS;
                entity.MAC_Address = machine.MAC_Address;
                entity.IsActive = machine.IsActive;
                entity.CrawlingMachineName = machine.CrawlingMachineName;
                entity.CarrierNos = machine.CarrierNos;
                entity.CycleTime = machine.CycleTime;
                entity.Conv_Run_StatusTag = machine.Conv_Run_StatusTag;
                entity.Conv_FirstStopSecond = machine.Conv_FirstStopSecond;
                entity.ConveryStop_ProcessActivate = machine.ConveryStop_ProcessActivate;
                entity.Printer1 = machine.Printer1;
                entity.Printer2 = machine.Printer2;
                entity.BC356AgentActive = machine.BC356AgentActive;
                entity.ERP_LocationCode = machine.ERP_LocationCode;
                entity.RejectionMachineUserName = machine.RejectionMachineUserName;
                entity.Rejection_Allows_Days = machine.Rejection_Allows_Days;

                await _context.SaveChangesAsync();
                return (true, "Machine updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task<int> DeleteAsync(decimal rowId)
        {
            var machine = await _context.Machines
                .FirstOrDefaultAsync(x => x.RowId == rowId);

            if (machine == null)
                return 0;

            _context.Machines.Remove(machine);
            return await _context.SaveChangesAsync();
        }
    }
}