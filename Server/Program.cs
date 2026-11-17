using System.Net;
using System.Net.Sockets;
using System.Text;

var listener = new TcpListener(IPAddress.Any, 5000);
listener.Start();
Console.WriteLine("Waiting for a connection...");

using var client = await listener.AcceptTcpClientAsync();
var stream = client.GetStream();
using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true)
{
    AutoFlush = true
};

var message = await reader.ReadLineAsync();
Console.WriteLine($"Received: {message}");
await writer.WriteLineAsync("Message received");