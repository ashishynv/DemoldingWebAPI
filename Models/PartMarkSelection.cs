namespace DemoldingWebAPI.Models
{
    public class PartMarkSelection
    {
        public int RowID { get; set; }
        public string ERPCode { get; set; } = string.Empty;
        public string SelectionCode { get; set; } = string.Empty;
        public int RowIndex { get; set; }
        public int ColIndex { get; set; }
    }
}