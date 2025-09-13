using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using codecrafters_http_server.src.Request;

namespace codecrafters_http_server.src.Response;

public class HttpResponse
{
    private static readonly Dictionary<int, string> StatusTexts = new Dictionary<int, string>
    {
        { 200, "OK" },
        { 201, "Created" },
        { 204, "No Content" },
        { 400, "Bad Request" },
        { 401, "Unauthorized" },
        { 403, "Forbidden" },
        { 404, "Not Found" },
        { 405, "Method Not Allowed" },
        { 500, "Internal Server Error" },
        { 501, "Not Implemented" },
        { 502, "Bad Gateway" },
        { 503, "Service Unavailable" }
    };

    public int StatusCode { get; private set; }
    public string StatusText { get; private set; }
    public Dictionary<string, string> Headers { get; private set; }
    public string Body { get; private set; }

    public HttpResponse()
    {
        Headers = new Dictionary<string, string>();
        Body = string.Empty;
        StatusCode = 200;
        StatusText = "OK";
    }

    public HttpResponse(int statusCode) : this()
    {
        SetStatus(statusCode);
    }

    public void SetStatus(int statusCode)
    {
        StatusCode = statusCode;
        StatusText = GetStatusText(statusCode);
    }

    public void SetHeader(string name, string value)
    {
        Headers[name] = value;
    }

    public void SetBody(string body)
    {
        Body = body ?? string.Empty;
        SetHeader("Content-Length", Body.Length.ToString());
    }

    public void SetContentType(string contentType)
    {
        SetHeader("Content-Type", contentType);
    }

    public void SetContentEncoding(string contentEncoding)
    {
        if (contentEncoding != "gzip")
            return;

        SetHeader("Content-Encoding", contentEncoding);
    }

    public byte[] GetResponse(HttpRequest request, string? filesDirectory)
    {
        try
        {
            ProcessRequest(request, filesDirectory);
            return BuildResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing request: {ex.Message}");
            SetStatus(500);
            SetBody("Internal Server Error");
            return BuildResponse();
        }
    }

    private void ProcessRequest(HttpRequest request, string? filesDirectory)
    {
        var handler = CreateRequestHandler(request, filesDirectory);
        var result = handler.Handle();

        SetStatus(result.StatusCode);
        SetBody(result.Body);

        if (!string.IsNullOrEmpty(result.ContentEncoding))
        {
            SetContentEncoding(result.ContentEncoding);
        }

        if (!string.IsNullOrEmpty(result.ContentType))
        {
            SetContentType(result.ContentType);
        }
    }

    private IRequestHandler CreateRequestHandler(HttpRequest request, string? filesDirectory)
    {
        var path = request.Header.Path;
        var method = request.RequestLine.HttpMethod;
        var contentEncoding = request.Header.AdditionalHeader
            .FirstOrDefault(x => x.Key.ToLower() == "accept-encoding").Value;

        if (path.StartsWith("/files/"))
            return new FileRequestHandler(path, method, request.RequestBody, filesDirectory);

        if (path.StartsWith("/echo/"))
            return new EchoRequestHandler(path, contentEncoding);

        if (path == "/user-agent")
            return new UserAgentRequestHandler(request.Header.UserAgent);

        if (path == "/")
            return new RootRequestHandler();

        return new NotFoundRequestHandler();
    }

    private byte[] BuildResponse()
    {
        var response = new StringBuilder();
        response.Append($"HTTP/1.1 {StatusCode} {StatusText}\r\n");

        if(StatusCode != 201)
        {
            foreach (var header in Headers)
            {
                response.Append($"{header.Key}: {header.Value}\r\n");
            }
        }

        response.Append("\r\n");
        response.Append(Body);

        string responseString = response.ToString();
        Console.WriteLine(responseString);
        return Encoding.UTF8.GetBytes(responseString);
    }

    private static string GetStatusText(int statusCode)
    {
        return StatusTexts.TryGetValue(statusCode, out string? text) ? text : "Unknown";
    }
}

public class RequestResult
{
    public int StatusCode { get; set; }
    public string Body { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public string? ContentEncoding { get; set; }
}

public interface IRequestHandler
{
    RequestResult Handle();
}

public class EchoRequestHandler : IRequestHandler
{
    private readonly string _path;
    private readonly string _contentEncoding;

    public EchoRequestHandler(string path, string? contentEncoding)
    {
        _path = path;
        _contentEncoding = contentEncoding;
    }

    public RequestResult Handle()
    {
        return new RequestResult
        {
            StatusCode = 200,
            Body = _path.Substring("/echo/".Length),
            ContentType = "text/plain",
            ContentEncoding = _contentEncoding
        };
    }
}

public class UserAgentRequestHandler : IRequestHandler
{
    private readonly string? _userAgent;

    public UserAgentRequestHandler(string? userAgent)
    {
        _userAgent = userAgent;
    }

    public RequestResult Handle()
    {
        return new RequestResult
        {
            StatusCode = 200,
            Body = _userAgent ?? string.Empty,
            ContentType = "text/plain"
        };
    }
}

public class RootRequestHandler : IRequestHandler
{
    public RequestResult Handle()
    {
        return new RequestResult { StatusCode = 200 };
    }
}

public class NotFoundRequestHandler : IRequestHandler
{
    public RequestResult Handle()
    {
        return new RequestResult { StatusCode = 404 };
    }
}
