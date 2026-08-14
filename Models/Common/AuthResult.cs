namespace DemoldingWebAPI.Models.Common
{
    public class AuthResult
    {
        public string EmpCode { get; set; } = string.Empty;
        public string? PWD { get; set; }
        public string? Display { get; set; }
        public string? CompanyName { get; set; }
        public bool IsAdmin { get; set; }
        public string? UserRole { get; set; }
    }
}