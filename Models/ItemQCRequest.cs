namespace DemoldingWebAPI.Models
{
    public class ItemQCRequest
    {
        public string SerialNo { get; set; } = string.Empty;
        public string QCStatus { get; set; } = string.Empty;  // Approved, Rejected
        public string? ReasonCode { get; set; }
        public string? Remarks { get; set; }
    }
}