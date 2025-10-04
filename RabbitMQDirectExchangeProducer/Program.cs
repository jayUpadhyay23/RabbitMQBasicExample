using RabbitMQ.Client;
using System.Text;

var factory = new ConnectionFactory() { HostName = "localhost"};

using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync("jay_exchange", ExchangeType.Direct);

string[] priorities = { "high", "medium", "low" };

foreach (var priority in priorities)
{
    string message = $"Task with {priority} priority";
    var body = Encoding.UTF8.GetBytes(message);

    await channel.BasicPublishAsync(exchange: "jay_exchange",
                         routingKey: priority,
                         body: body);

    Console.WriteLine($"[x] Sent '{message}'");
}
