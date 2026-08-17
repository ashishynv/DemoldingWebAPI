namespace DemoldingWebAPI.Models
{
    public class BranchDto
    {
        public int RowID { get; set; }
        public int CompanyID { get; set; }  // Keep as int for frontend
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
    }
}