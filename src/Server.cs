using codecrafters_http_server.src;
using codecrafters_http_server.src.Request;
using codecrafters_http_server.src.Response;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src;
public class Server
{
    private static readonly int port = 4221;
    private static string? filesDirectory = null;
    public static async Task Main(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--directory" && i + 1 < args.Length)
            {
                filesDirectory = args[i + 1];
                Console.WriteLine($"Files directory set to: {filesDirectory}");
                break;
            }
        }

        TcpListener server = new TcpListener(IPAddress.Any, port);
        server.Start();

        while (true)
        {
            Socket clientSocket = await server.AcceptSocketAsync();
            _ = AcceptNewClient(clientSocket);
        }
    }

    private static async Task AcceptNewClient(Socket clientSocket)
    {
        var closeConnection = false;

        while (!closeConnection)
        {
            byte[] buffer = new byte[1024];
            int bytesReceived = await clientSocket.ReceiveAsync(buffer);

            if (bytesReceived == 0)
                return;

            string requestString = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
            var request = new HttpRequest().ParseRequest(requestString);

            var response = new HttpResponse().GetResponse(request, filesDirectory);
            clientSocket.SendAsync(response);

            closeConnection = request.Header.AdditionalHeader.FirstOrDefault(x => x.Key.ToLower() == "connection").Value == "close";

            if (closeConnection)
                clientSocket.Close();
        }
    }
}

