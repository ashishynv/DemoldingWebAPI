namespace DemoldingWebAPI.Models.Common
{
    public class LoginRequest
    {
        public string EmpCode { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}