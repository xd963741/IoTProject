namespace IoT.Shared.Models;

public class DeviceEvent
{
    public string DeviceId { get; set; }
    public DateTime Timestamp { get; set; }
    public double Temperature { get; set; }
    public string Status { get; set; }
}