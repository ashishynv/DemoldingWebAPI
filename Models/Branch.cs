namespace DemoldingWebAPI.Models
{
    public class Branch
    {
        public int RowID { get; set; }
        public decimal CompanyID { get; set; }  // ✅ Changed to decimal
        public string? BranchName { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? GSTNo { get; set; }
        public string? PAN { get; set; }
        public string? State { get; set; }
        public string? LocationName { get; set; }
        public int? CrawlingApplicationTimer { get; set; }
        public bool IsActive { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
    }
}