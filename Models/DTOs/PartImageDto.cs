namespace DemoldingWebAPI.Models
{
    public class PartImageDto
    {
        public string ERPCode { get; set; } = string.Empty;
        public string? ImageBase64 { get; set; }
        public string? MarkedImageBase64 { get; set; }
    }
}