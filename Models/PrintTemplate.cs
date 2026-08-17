namespace DemoldingWebAPI.Models
{
    public class PrintTemplate
    {
        public int RowID { get; set; }
        public string PrnName { get; set; } = string.Empty;
        public string prnFile { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }
    }
}