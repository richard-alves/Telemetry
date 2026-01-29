namespace WebApplication2.Models
{
    public class Telemetry
    {
        public string? ClientId { get; set; }
        public string? Timestamp { get; set; }
        public float CpuUsage { get; set; }
        public float MemoryUsage { get; set; }
        public int DiskErrors { get; set; }
        public int NetworkLatency { get; set; }
    }
}