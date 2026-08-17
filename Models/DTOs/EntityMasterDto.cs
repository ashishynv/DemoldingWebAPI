namespace DemoldingWebAPI.Models
{
    public class EntityMasterDto
    {
        public int RowID { get; set; }
        public string EntityCode { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}