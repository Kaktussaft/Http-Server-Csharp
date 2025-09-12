using codecrafters_http_server.src;
using codecrafters_http_server.src.ParseRequest;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src;
public class Server
{
    private static readonly int port = 4221;
    public static async Task Main(string[] args)
    {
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
        try
        {
            byte[] buffer = new byte[1024];
            int bytesReceived = await clientSocket.ReceiveAsync(buffer);

            if (bytesReceived == 0)
                return;

            string requestString = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
            var httpRequest = new HttpRequest().ParseRequest(requestString);
            var response = new HttpResponse().GetResponse(httpRequest);
            clientSocket.SendAsync(response);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling client: {ex.Message}");
        }
        finally
        {
            clientSocket.Close();
        }
        clientSocket.Close();
    }
}

