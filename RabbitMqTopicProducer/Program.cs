// See https://aka.ms/new-console-template for more information
using RabbitMQ.Client;
using System.Text;

// Create a factory
var factory = new ConnectionFactory() { HostName = "localhost" };

// Create a connection 
using var connection =  await factory.CreateConnectionAsync();

//Create a channel
using var channel = await connection.CreateChannelAsync();

// declare a topic exchange
await channel.ExchangeDeclareAsync("topic_logs", type: ExchangeType.Topic, durable: true);

while(1==1)
{
    var routingKey = Console.ReadLine();
    if(string.IsNullOrEmpty(routingKey) ) break;
    var message = $"Hello World! from {routingKey}";
    var body = Encoding.UTF8.GetBytes(message);
    await channel.BasicPublishAsync(exchange: "topic_logs", routingKey: routingKey, body: body);
    Console.WriteLine($" [x] Sent '{routingKey}':'{message}'");
}

Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();