// See https://aka.ms/new-console-template for more information
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

//Create a factory
var factory = new ConnectionFactory() { HostName = "localhost"};

// using factory, Create a connection
using var connection = await factory.CreateConnectionAsync();

// using connection, create a channel
using var channel = await connection.CreateChannelAsync();

// declare the rabbitmq queue using channel
await channel.QueueDeclareAsync(queue: "JayQueue",
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

// create a AsyncEventingBasicConsumer for consuming the messages
var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (ch, ea) =>
{
    var body = ea.Body.ToArray();
    // copy or deserialise the payload
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"[x] Received: {message}");
    //await channel.BasicAckAsync(ea.DeliveryTag, false);
};

await channel.BasicConsumeAsync(queue: "JayQueue",
                             autoAck: false,
                             consumer: consumer);


Console.WriteLine("Waiting for messages. Press [enter] to exit.");
Console.ReadLine();


