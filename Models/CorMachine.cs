namespace DemoldingWebAPI.Models
{
    public class CorMachine
    {
        public decimal RowId { get; set; }
        public decimal? CompID { get; set; }
        public decimal? BranchID { get; set; }
        public string? PlantID { get; set; }
        public string MachineCode { get; set; } = string.Empty;
        public string? TagName { get; set; }
        public string? TagDtType { get; set; }
        public string? PLC_IP_Address { get; set; }
        public string? PLC_Comm_Tag { get; set; }
        public string? PLC_Comm_TagDtType { get; set; }
        public string? Machine_Prn_Type { get; set; }

        // ✅ Change from bool to bool? (nullable)
        public bool? IsPrintable { get; set; }  // Changed

        public string? ItemPrintIntervalMM { get; set; }
        public string? ItemPrintIntervalSS { get; set; }
        public string? MAC_Address { get; set; }

        // ✅ Change from bool to bool? (nullable)
        public bool? IsActive { get; set; }  // Changed

        public string? CrawlingMachineName { get; set; }
        public int? StickerCapacityNos { get; set; }
        public int? StickerCounter { get; set; }
        public int? CarrierNos { get; set; }
        public TimeSpan? CycleTime { get; set; }
        public string? Conv_Run_StatusTag { get; set; }
        public int? Conv_FirstStopSecond { get; set; }

        // ✅ Change from bool to bool? (nullable)
        public bool? ConveryStop_ProcessActivate { get; set; }  // Changed

        public string? ActivePrinter { get; set; }
        public int? PrinterFailOverStickerCapacityNos { get; set; }
        public int? PrinterFailOverStickerCounter { get; set; }
        public string? Printer1 { get; set; }
        public string? Printer2 { get; set; }

        // ✅ Change from bool to bool? (nullable)
        public bool? BC356AgentActive { get; set; }  // Changed

        public string? ERP_LocationCode { get; set; }
        public string? RejectionMachineUserName { get; set; }
        public decimal? Rejection_Allows_Days { get; set; }

        // Audit fields
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifedBy { get; set; }
    }
}