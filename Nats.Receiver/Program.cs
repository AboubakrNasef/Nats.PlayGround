
using NATS.Client.Core;
using NATS.Net;
Console.WriteLine("Receiver");
await using NatsClient nc = new NatsClient("demo.nats.io");

Console.Write("Enter your room: ");
string? room = Console.ReadLine();

Console.WriteLine($"Listening for messages on 'hello.{room}.>'");

await foreach (NatsMsg<string> msg in nc.SubscribeAsync<string>(subject: $"hello.{room}.>"))
{
	Console.WriteLine($"Received: {msg.Subject}: {msg.Data}");
}
