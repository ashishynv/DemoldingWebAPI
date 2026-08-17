namespace DemoldingWebAPI.Models
{
    public class PartMarkSelectionDto
    {
        public string ERPCode { get; set; } = string.Empty;
        public string SelectionCode { get; set; } = string.Empty;
        public List<MarkPoint> Points { get; set; } = new();
    }

    public class MarkPoint
    {
        public int RowIndex { get; set; }
        public int ColIndex { get; set; }
    }
}