namespace DemoldingWebAPI.Models
{
    public class UserInfo
    {
        public string EmpCode { get; set; } = string.Empty;
        public byte[]? UserKey { get; set; }
        public string? Passphrase { get; set; }
        public string? Location { get; set; }
        public string? UserRole { get; set; }
        public bool? IsAdmin { get; set; }
        public bool? IsLocked { get; set; }
        public bool? IsActive { get; set; }
        public int? FailAttempt { get; set; }
        public string? MAC_Address { get; set; }
        public string? MachineMap { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? Modified { get; set; }
        public string? ModifiedBy { get; set; }  // ✅ Database column name se match karo
    }
}