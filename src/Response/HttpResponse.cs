using codecrafters_http_server.src.Request;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection.PortableExecutable;
using System.Text;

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
    public byte[] BodyBytes { get; private set; }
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

    public void SetBodyBytes(byte[] bodyBytes)
    {
        BodyBytes = bodyBytes ?? Array.Empty<byte>();
        Body = string.Empty; // 
        SetHeader("Content-Length", BodyBytes.Length.ToString());
    }

    public void SetContentType(string contentType)
    {
        SetHeader("Content-Type", contentType);
    }

    public void SetContentEncoding(string contentEncoding)
    {
        if (!contentEncoding.Contains("gzip"))
            return;

        SetHeader("Content-Encoding", "gzip");
    }

    public void SetConnection(string connection)
    {
        SetHeader("Connection", "close");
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
        if (result.BodyBytes != null)
        {
            SetBodyBytes(result.BodyBytes);
        }
        else
        {
            var asBytes = Encoding.UTF8.GetBytes(result.Body.ToString());
            SetBodyBytes(asBytes);
        }

        if (!string.IsNullOrEmpty(result.ContentEncoding))
        {
            SetContentEncoding(result.ContentEncoding);
        }

        if (!string.IsNullOrEmpty(result.ContentType))
        {
            SetContentType(result.ContentType);
        }

        if (!string.IsNullOrEmpty(request.Header.Connection))
        {
            SetConnection(request.Header.Connection);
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
        var headerBuilder = new StringBuilder();
        headerBuilder.Append($"HTTP/1.1 {StatusCode} {StatusText}\r\n");

        if (StatusCode != 201)
        {
            foreach (var header in Headers)
            {
                headerBuilder.Append($"{header.Key}: {header.Value}\r\n");
            }
        }

        headerBuilder.Append("\r\n");
        byte[] headerBytes = Encoding.UTF8.GetBytes(headerBuilder.ToString());
        byte[] response = new byte[headerBytes.Length + BodyBytes.Length];
        Array.Copy(headerBytes, 0, response, 0, headerBytes.Length);
        Array.Copy(BodyBytes, 0, response, headerBytes.Length, BodyBytes.Length);

        Console.WriteLine(headerBuilder.ToString());
        return response;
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
    public byte[] BodyBytes { get; set; }
    public string? ContentType { get; set; }
    public string? Connection { get; set; }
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
    private readonly string? _connection;

    public EchoRequestHandler(string path, string? contentEncoding)
    {
        _path = path;
        _contentEncoding = contentEncoding;
    }

    public RequestResult Handle()
    {
        var encoding = string.Empty;
        var body = _path.Substring("/echo/".Length);
        byte[]? bodyBytes = null;

        if(_contentEncoding != null)
        {
            if (_contentEncoding.Contains("gzip"))
            {
                encoding = "gzip";
                bodyBytes = GZipCompress(body);
            }
        }

        return new RequestResult
        {
            StatusCode = 200,
            Body = bodyBytes == null ? body : string.Empty,
            BodyBytes = bodyBytes,
            ContentType = "text/plain",
            ContentEncoding = encoding
        };
    }

    private static byte[] GZipCompress(string text)
    {
        byte[] inputBytes = Encoding.UTF8.GetBytes(text);

        using (var outputStream = new MemoryStream())
        {
            using (var gzipStream = new GZipStream(outputStream, CompressionMode.Compress))
            {
                gzipStream.Write(inputBytes, 0, inputBytes.Length);
            }
            return outputStream.ToArray();
        }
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
