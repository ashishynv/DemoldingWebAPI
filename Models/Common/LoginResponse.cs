namespace DemoldingWebAPI.Models.Common
{
    public class LoginResponse
    {
        public string EmpCode { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public string UserRole { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}