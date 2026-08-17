namespace DemoldingWebAPI.Models
{
    public class Shift
    {
        // ✅ Changed from int to decimal (matches numeric(18,0))
        public decimal RowID { get; set; }

        public string ShiftCode { get; set; } = string.Empty;
        public string? ShiftName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? TotalHrs { get; set; }
        public decimal? TotalMins { get; set; }
        public decimal? ActualRunningTime { get; set; }

        // ✅ These are int in database
        public int? EffClr1 { get; set; }
        public int? EffClr2 { get; set; }
        public int? EffClr3 { get; set; }
        public int? IsActive { get; set; }
        public int? BufferMinutes { get; set; }
        public int? ShiftTotalSeconds { get; set; }

        // Audit fields
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }
    }
}