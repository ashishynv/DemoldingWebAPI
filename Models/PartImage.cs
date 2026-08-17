namespace DemoldingWebAPI.Models
{
    public class PartImage
    {
        public string ERPCode { get; set; } = string.Empty;
        public byte[]? ImageData { get; set; }
        public byte[]? MarkedImageData { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }
    }
}