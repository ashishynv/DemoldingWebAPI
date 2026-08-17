namespace DemoldingWebAPI.Models
{
    public class QRSequenceRequest
    {
        public string CustomerPartNo { get; set; } = string.Empty;
        public int Method { get; set; } = 1;  // 1 = Method1, 2 = Method2
    }
}