
namespace API.Entities
{
    public class Position
    {
        public int Id { get; set; }
        public string DeviceId { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime Timestamp { get; set; }
        public double? Speed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}