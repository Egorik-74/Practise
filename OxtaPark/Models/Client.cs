using System;

namespace OxtaPark.Models
{
    /// <summary>Rental client.</summary>
    public class Client
    {
        public string ClientCode   { get; set; }
        public string FullName     { get; set; }
        public string PassportData { get; set; }
        public DateTime BirthDate  { get; set; }
        public string Address      { get; set; }
        public string Email        { get; set; }
        public string Phone        { get; set; }
    }
}
