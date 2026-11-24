using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    class Program
    {
        public static string OutputDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Diagnostics");
        
        
        static async Task Main(string[] args)
        {
            Directory.CreateDirectory(OutputDirectory);
            await StartServer();
        }
        static async Task StartServer()
        {
            var listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();

            try
            {
                while (true)
                {
                    Console.WriteLine("Waiting for a connection...");
                    using var client = await listener.AcceptTcpClientAsync();
                    var stream = client.GetStream();
                    using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
                    using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true)
                    {
                        AutoFlush = true
                    };

                    var filePath = Path.Combine(OutputDirectory, "System Report.txt");
                    var message = await reader.ReadToEndAsync();

                    await File.AppendAllTextAsync(
                        filePath,
                        message + Environment.NewLine + "#################" + Environment.NewLine);

                    await writer.WriteLineAsync("Message received");
                }
            }
            finally
            {
                listener.Stop();
            }
        }
    }
}
