using System.Net.Sockets;
using System.Text;

using var client = new TcpClient();
await client.ConnectAsync("192.168.1.25", 5000); // Use the server's IP
var stream = client.GetStream();
using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true)
{
    AutoFlush = true
};

await writer.WriteLineAsync("Hello from the other machine");
Console.WriteLine(await reader.ReadLineAsync());