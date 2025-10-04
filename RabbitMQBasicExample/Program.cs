// See https://aka.ms/new-console-template for more information

using RabbitMQ.Client;
using System.Text;

//create a factory first
var factory = new ConnectionFactory() { HostName = "localhost" };

// Create a connection using factory
using var connection = factory.CreateConnectionAsync().Result;

// Create a channel using connection
using var channel = connection.CreateChannelAsync().Result;

// declare the rabbitmq queue
await channel.QueueDeclareAsync(queue: "JayQueue",
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

// Create a message
string message = "Hello RabbitMQ!";
var body = Encoding.UTF8.GetBytes(message);

//publish the message
await channel.BasicPublishAsync(exchange: "", routingKey: "JayQueue", body: body);

Console.WriteLine($"[x] Sent: {message}");


