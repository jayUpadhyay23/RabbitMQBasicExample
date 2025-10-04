// See https://aka.ms/new-console-template for more information
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;


// create a factory
//This just for making a connection with local rabbitmq server, for actual use case we will have to provide the usename, password, hostname and virtualhost details
var factory = new ConnectionFactory() { HostName = "localhost" };

//create a connection
var connection = await factory.CreateConnectionAsync();

//create a channel
var channel = await connection.CreateChannelAsync();

//declare the exchange
await channel.ExchangeDeclareAsync("topic_logs", ExchangeType.Topic, durable: true);

//Declare a queue and bind it to an exchage based on specific routing
var queueDeclareResult = await channel.QueueDeclareAsync(autoDelete:false);
var queueName = queueDeclareResult.QueueName;
await channel.QueueBindAsync(queueName, "topic_logs", args[0]);

//speed.color.animal -> routingKeyfast

//declare the consumer
var consumer = new AsyncEventingBasicConsumer(channel);

//Handle the ReceiveAsync event
consumer.ReceivedAsync += Consumer_ReceivedAsync;

//start the BasicCosnumeQueue on the channel
await channel.BasicConsumeAsync(queueName, autoAck: true, consumer);

Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();

Task Consumer_ReceivedAsync(object sender, BasicDeliverEventArgs eventarg)
{
    var body = eventarg.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    var routingKey = eventarg.RoutingKey;
    Console.WriteLine($" [x] Received '{routingKey}':'{message}'");
    return Task.CompletedTask;
}