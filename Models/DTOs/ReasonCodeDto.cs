namespace DemoldingWebAPI.Models
{
    public class ReasonCodeDto
    {
        public string ReasonCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public string? Rejection_marking_Requirement { get; set; }
        public int? Max_Touch { get; set; }
        public string? ERPReasonCode { get; set; }
    }
}