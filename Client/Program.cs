using System.Net.Sockets;
using System.Text;

namespace Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            await StartClient();
        }

        static async Task StartClient()
        {
            var desktopPath = Environment.GetFolderPath(
            Environment.SpecialFolder.Desktop);
            var filePath = Path.Combine(desktopPath, "SystemInfo.txt");
            var message = await File.ReadAllTextAsync(filePath);
            using var client = new TcpClient();
            await client.ConnectAsync("192.168.50.1", 5000);
            var stream = client.GetStream();
            var bytes = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(bytes);
            client.Client.Shutdown(SocketShutdown.Send);
            using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
            Console.WriteLine(await reader.ReadLineAsync());
            File.Delete(filePath);
        }
    }
}
