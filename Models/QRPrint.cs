namespace DemoldingWebAPI.Models
{
    public class QRPrint
    {
        public int SrNo { get; set; }
        public string BatchCode { get; set; } = string.Empty;
        public string CustomerPartNo { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string ERPCode { get; set; } = string.Empty;
        public string SerialNo { get; set; } = string.Empty;
        public string QRCodeNo { get; set; } = string.Empty;
        public string CreatedDate { get; set; } = string.Empty;
        public string CreatedTime { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string StringRowId { get; set; } = string.Empty;
        public string MachineCode { get; set; } = string.Empty;
        public string ShiftCode { get; set; } = string.Empty;
        public string UniqueNumber { get; set; } = string.Empty;
        public string MoldNumber { get; set; } = string.Empty;
        public string VendorCode { get; set; } = string.Empty;
        public string SMCPartNo { get; set; } = string.Empty;
        public string ItemNickName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string Machine_Prn_Type { get; set; } = string.Empty;
        public string ManualPrintReason { get; set; } = string.Empty;
        public string QCStatus { get; set; } = string.Empty;
        public DateTime? QCDate { get; set; }
        public DateTime? Created { get; set; }
    }
}