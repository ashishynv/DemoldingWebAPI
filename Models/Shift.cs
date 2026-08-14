namespace DemoldingWebAPI.Models
{
    public class Shift
    {
        public int RowID { get; set; }
        public string ShiftCode { get; set; } = string.Empty;
        public string? ShiftName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? TotalHrs { get; set; }
        public int? TotalMins { get; set; }
        public int? ActualRunningTime { get; set; }
        public int? EffClr1 { get; set; }
        public int? EffClr2 { get; set; }
        public int? EffClr3 { get; set; }
        public bool IsActive { get; set; }

        // Add audit fields
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }
    }
}