namespace DemoldingWebAPI.Models
{
    public class User
    {
        public string EmpCode { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? NickName { get; set; }
        public string? Location { get; set; }
        public int StateCode { get; set; }
        public bool IsActive { get; set; }
    }
}