namespace OxtaPark.Models
{
    /// <summary>A rentable service (item).</summary>
    public class Service
    {
        public int     ServiceID    { get; set; }
        public string  ServiceName  { get; set; }
        public string  ServiceCode  { get; set; }
        public decimal PricePerHour { get; set; }

        // Runtime property: selected in order form
        public bool IsSelected { get; set; }

        public override string ToString() => $"{ServiceName} ({ServiceCode}) — {PricePerHour} руб./ч";
    }
}
