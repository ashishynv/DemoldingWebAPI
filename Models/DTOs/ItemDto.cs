
namespace DemoldingWebAPI.Models
{
    public class ItemDto
    {
        public decimal RowID { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string? ItemName { get; set; }
        public string? ERPCode { get; set; }
        public string? CustomerPartNumber { get; set; }
        public string? SMCPartNo { get; set; }
        public string? MoldNumber { get; set; }
        public string? VendorCode { get; set; }
        public string? NickName { get; set; }
        public string? ItemPrintIntervalMM { get; set; }
        public string? ItemPrintIntervalSS { get; set; }
        public bool IsActive { get; set; }
        public bool IsPrintable { get; set; }
        public int? FSC_Factor { get; set; }
        public string? prnTemplateCode { get; set; }
        public int? QRCodeNoMethod { get; set; }
        public decimal? FBE_Unit { get; set; }
        public decimal? Cost_PerUnit { get; set; }
        public string? Model_Number { get; set; }
        public string? CustomerName { get; set; }
    }
}
