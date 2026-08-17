namespace DemoldingWebAPI.Models
{
    public class BC365Agent
    {
        public int ID { get; set; }
        public string TimeSchedule { get; set; } = string.Empty;
        public string EmailTo { get; set; } = string.Empty;
        public string? EmailCC { get; set; }
        public string APIUsername { get; set; } = string.Empty;
        public string APIPassword { get; set; } = string.Empty;
        public string APIURL { get; set; } = string.Empty;
        public int IntervalSeconds { get; set; }
        public string SenderEmailID { get; set; } = string.Empty;
        public string SenderEmailPassword { get; set; } = string.Empty;
        public string SMTPClient { get; set; } = string.Empty;
        public int SMTPPort { get; set; }
        public bool EnableSSL { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }
    }
}