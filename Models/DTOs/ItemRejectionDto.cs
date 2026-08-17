namespace DemoldingWebAPI.Models
{
    public class ItemRejectionDto
    {
        public string SerialNo { get; set; } = string.Empty;
        public string CustomerPartNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string ERPCode { get; set; } = string.Empty;
        public string MachineCode { get; set; } = string.Empty;
        public string ShiftCode { get; set; } = string.Empty;
        public string MoldNumber { get; set; } = string.Empty;
        public string VendorCode { get; set; } = string.Empty;
        public string SMCPartNo { get; set; } = string.Empty;
        public string QCStatus { get; set; } = string.Empty;
        public string ReasonCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? QCDate { get; set; }
        public DateTime? Created { get; set; }
    }
}