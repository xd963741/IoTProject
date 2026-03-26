using Confluent.Kafka;
using IoT.Shared.Models;
using IoT.Shared.Models;
using StackExchange.Redis;
using System.Text.Json;

var redis = ConnectionMultiplexer.Connect("localhost").GetDatabase();

var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "smartcampus-group",
    AutoOffsetReset = AutoOffsetReset.Earliest
};

using var consumer = new ConsumerBuilder<string, string>(config).Build();
consumer.Subscribe("device-events");

while (true)
{
    var result = consumer.Consume();
    var deviceEvent = JsonSerializer.Deserialize<DeviceEvent>(result.Message.Value);

    // 存 Redis
    redis.StringSet($"device:{deviceEvent.DeviceId}", result.Message.Value);

    Console.WriteLine($"Stored in Redis: {result.Message.Value}");
}