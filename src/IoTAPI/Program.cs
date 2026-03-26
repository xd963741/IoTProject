using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var redis = ConnectionMultiplexer.Connect("localhost").GetDatabase();

// GET /device/{id}
app.MapGet("/device/{id}", (string id) =>
{
    var data = redis.StringGet($"device:{id}");
    return data.HasValue ? data.ToString() : "Not found";
});

app.Run();