using System;

namespace OxtaPark.Models
{
    /// <summary>One row in the login history log.</summary>
    public class LoginHistoryEntry
    {
        public int      LogID        { get; set; }
        public string   EmployeeID   { get; set; }
        public string   Login        { get; set; }
        public DateTime LoginTime    { get; set; }
        public string   LoginResult  { get; set; }
        public string   FullName     { get; set; }
    }
}
