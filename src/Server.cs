using codecrafters_http_server.src;
using codecrafters_http_server.src.ParseRequest;
using System.Net;
using System.Net.Sockets;
using System.Text;


TcpListener server = new TcpListener(IPAddress.Any, 4221);
server.Start();

while (true)
{
    var clientSocket = server.AcceptSocket();
    byte[] buffer = new byte[1024];
    int bytesReceived = clientSocket.Receive(buffer);
    string requestString = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
    var httpRequest = new HttpRequest().ParseRequest(requestString);

    if(httpRequest.Headers.Path == "/")
    {
        var response = new HttpResponse(200).GetResponse(200);
        clientSocket.Send(response);
    }
    else
    {
        var response = new HttpResponse(404).GetResponse(404);
        clientSocket.Send(response);
    }
    clientSocket.Close();
}
