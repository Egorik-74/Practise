namespace OxtaPark.Models
{
    /// <summary>Represents a system employee (user account).</summary>
    public class Employee
    {
        public string EmployeeID    { get; set; }
        public int    RoleID        { get; set; }
        public string RoleName      { get; set; }
        public string FullName      { get; set; }
        public string Login         { get; set; }
        public bool   IsBlocked     { get; set; }
        public int    FailedAttempts { get; set; }
    }
}
