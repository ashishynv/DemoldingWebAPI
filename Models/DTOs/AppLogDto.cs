namespace DemoldingWebAPI.Models
{
    public class AppLogDto
    {
        public int RowID { get; set; }
        public string Category { get; set; } = string.Empty;
        public string LogMessage { get; set; } = string.Empty;
        public string LogType { get; set; } = string.Empty;
        public string LogSystem { get; set; } = string.Empty;
        public DateTime? Created { get; set; }
    }
}