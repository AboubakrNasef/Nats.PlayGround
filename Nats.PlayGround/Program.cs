

using NATS.Net;
Console.WriteLine("Publisher");
await using NatsClient nc = new NatsClient("demo.nats.io");

Console.Write("Enter your room: ");
string? room = Console.ReadLine();

Console.Write("Enter your name: ");
string? name = Console.ReadLine();

while (true)
{
	Console.Write("Enter a message to publish: ");
	string? message = Console.ReadLine();
	await nc.PublishAsync(subject: $"hello.{room}.{name}", data: message);
}