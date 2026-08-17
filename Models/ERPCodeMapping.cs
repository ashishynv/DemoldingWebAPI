namespace DemoldingWebAPI.Models
{
    public class ERPCodeMapping
    {
        public int RowID { get; set; }
        public string CustomerPartNo { get; set; } = string.Empty;
        public string ERPItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }
    }
}