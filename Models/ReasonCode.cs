namespace DemoldingWebAPI.Models
{
    public class ReasonCode
    {
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public string? Rejection_marking_Requirement { get; set; }
        public int? Max_Touch { get; set; }
        public string? ERPReasonCode { get; set; }
    }
}