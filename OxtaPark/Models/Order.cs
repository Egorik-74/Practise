using System;
using System.Collections.Generic;

namespace OxtaPark.Models
{
    /// <summary>A rental order.</summary>
    public class Order
    {
        public int      OrderID       { get; set; }
        public string   OrderCode     { get; set; }
        public DateTime CreatedDate   { get; set; }
        public TimeSpan CreatedTime   { get; set; }
        public string   ClientCode    { get; set; }
        public string   ClientName    { get; set; }
        public string   Status        { get; set; }
        public DateTime? ClosedDate   { get; set; }
        public int      RentalMinutes { get; set; }
        public string   EmployeeID    { get; set; }
        public List<Service> Services { get; set; } = new List<Service>();
    }
}
