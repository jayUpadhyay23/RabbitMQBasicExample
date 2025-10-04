using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

var factory = new ConnectionFactory() { HostName = "localhost"};

using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync("jay_exchange", ExchangeType.Direct);

await channel.QueueDeclareAsync("jay_priority_queue", autoDelete: false);

await channel.QueueBindAsync(queue: "jay_priority_queue", exchange: "jay_exchange",routingKey: "high");

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (ch, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"[x] Received: {message}");
};

await channel.BasicConsumeAsync(queue: "jay_priority_queue", autoAck: true, consumer: consumer);
Console.ReadLine();
