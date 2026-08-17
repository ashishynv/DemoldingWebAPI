namespace DemoldingWebAPI.Models
{
    public class ShiftDto
    {
        // ✅ Changed from int to decimal
        public decimal RowID { get; set; }

        public string ShiftCode { get; set; } = string.Empty;
        public string? ShiftName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? TotalHrs { get; set; }
        public decimal? TotalMins { get; set; }
        public decimal? ActualRunningTime { get; set; }
        public int? EffClr1 { get; set; }
        public int? EffClr2 { get; set; }
        public int? EffClr3 { get; set; }
        public int? IsActive { get; set; }
        public int? BufferMinutes { get; set; }
        public int? ShiftTotalSeconds { get; set; }
    }
}