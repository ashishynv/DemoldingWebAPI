namespace DemoldingWebAPI.Models
{
    public class CreateUserRequest
    {
        public string EmpCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string NickName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int StateCode { get; set; }
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; } = true;
        public string CreatedBy { get; set; } = string.Empty;
    }
}