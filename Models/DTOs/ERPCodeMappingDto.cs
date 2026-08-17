namespace DemoldingWebAPI.Models
{
    public class ERPCodeMappingDto
    {
        public int RowID { get; set; }
        public string CustomerPartNo { get; set; } = string.Empty;
        public string ERPItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}