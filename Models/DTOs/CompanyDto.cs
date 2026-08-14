namespace DemoldingWebAPI.Models
{
    public class CompanyDto
    {
        public int RowID { get; set; }
        public string? CompanyName { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? GSTNo { get; set; }
        public string? PAN { get; set; }
        public string? State { get; set; }
        public bool IsActive { get; set; }
    }
}