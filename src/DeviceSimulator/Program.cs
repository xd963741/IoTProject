using Confluent.Kafka;
using IoT.Shared.Models;
using System.Text.Json;

var config = new ProducerConfig { BootstrapServers = "localhost:9092" };

using var producer = new ProducerBuilder<string, string>(config).Build();

var random = new Random();
while (true)
{
    var deviceEvent = new DeviceEvent
    {
        DeviceId = "device001",
        Timestamp = DateTime.UtcNow,
        Temperature = 20 + random.NextDouble() * 10,
        Status = "OK"
    };

    var message = new Message<string, string>
    {
        Key = deviceEvent.DeviceId,
        Value = JsonSerializer.Serialize(deviceEvent)
    };

    await producer.ProduceAsync("device-events", message);
    Console.WriteLine($"Sent: {message.Value}");
    await Task.Delay(1000);
}