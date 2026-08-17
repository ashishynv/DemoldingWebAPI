namespace DemoldingWebAPI.Models
{
    public class PrintTemplateDto
    {
        public int RowID { get; set; }
        public string PrnName { get; set; } = string.Empty;
        public string prnFile { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}