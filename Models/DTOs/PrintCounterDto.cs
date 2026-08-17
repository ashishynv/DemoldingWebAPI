namespace DemoldingWebAPI.Models
{
    public class PrintCounterDto
    {
        public int RowID { get; set; }
        public string MAC_Address { get; set; } = string.Empty;
        public DateTime PrintDate { get; set; }
        public int StickerInRoll { get; set; }
        public int PrintedStickers { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
    }
}