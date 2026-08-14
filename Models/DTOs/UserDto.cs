namespace DemoldingWebAPI.Models
{
    public class UserDto
    {
        public string EmpCode { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? NickName { get; set; }
        public string? Location { get; set; }
        public int StateCode { get; set; }
        public string? UserRole { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public bool IsActive { get; set; }
    }
}