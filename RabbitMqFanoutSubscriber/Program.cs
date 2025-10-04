// See https://aka.ms/new-console-template for more information
using RabbitMQ.Client;

// create a factory
var factory = new ConnectionFactory();

//create a connection
var connection = await  factory.CreateConnectionAsync();

//ceate a channel
var channel =  await connection.CreateChannelAsync();

//declare a exchange
await channel.ExchangeDeclareAsync("pub_sub", ExchangeType.Fanout);

//declare a Queue
var queue = await channel.QueueDeclareAsync();
var queueName = queue.QueueName;
await channel.QueueBindAsync(queueName, "pub_sub", "");