using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using codecrafters_http_server.src.ParseRequest;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.HttpResponse
{
    public class HttpResponse
    {
        public int StatusCode { get; private set; }
        public string StatusText { get; private set; }
        public Dictionary<string, string> Header { get; private set; }
        public string Body { get; private set; }
        public string ContentType { get; set; } = "Content-Type: text/plain\r\n";
        public string ContentLenght { get; set; } = "Content-Length: ";

        public HttpResponse() { }
        public HttpResponse(int code)
        {
            StatusCode = code;
            Header = new Dictionary<string, string>();
            Body = string.Empty;

            StatusText = code switch
            {
                200 => "OK",
                201 => "Created",
                204 => "No Content",
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                405 => "Method Not Allowed",
                500 => "Internal Server Error",
                501 => "Not Implemented",
                502 => "Bad Gateway",
                503 => "Service Unavailable",
                _ => "Unknown"
            };
        }

        public byte[] GetResponse(HttpRequest httpRequest)
        {
            StatusCode = GetStatusCode(httpRequest);
            Header = new Dictionary<string, string>();
            StatusText = GetStatusText(StatusCode);
            var response = new StringBuilder();
            response.Append($"HTTP/1.1 {StatusCode} {StatusText}");

            foreach (var header in Header)
            {
                response.Append($"{header.Key}: {header.Value}");
            }

            if (httpRequest.RequestBody != null)
            {
                response.Append("\r\n");
                Body = httpRequest.RequestBody;
                var lenght = httpRequest.Header.ContentLength;
                response.Append(ContentType);
                response.Append(ContentLenght);
                response.Append(lenght);
            }

            response.Append("\r\n\r\n");
            response.Append(Body);
            string responseString = response.ToString();
            Console.WriteLine(responseString);
            return Encoding.UTF8.GetBytes(response.ToString());
        }

        private int GetStatusCode(HttpRequest httpRequest)
        {
            if (httpRequest.Header.Path.Contains("/echo")
                || httpRequest.RequestBody != null
                || httpRequest.Header.Path == "/")
            {
                return 200;
            }
            else
                return 404;
        }

        public string GetStatusText(int code)
        {
            var result = code switch
            {
                200 => "OK",
                201 => "Created",
                204 => "No Content",
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                405 => "Method Not Allowed",
                500 => "Internal Server Error",
                501 => "Not Implemented",
                502 => "Bad Gateway",
                503 => "Service Unavailable",
                _ => "Unknown"
            };
            return result;
        }

        public HttpResponse SetHeader(string name, string value)
        {
            Header[name] = value;
            return this;
        }

        public HttpResponse SetBody(string body)
        {
            Body = body;
            if (!Header.ContainsKey("Content-Length"))
            {
                Header["Content-Length"] = Encoding.UTF8.GetByteCount(body).ToString();
            }
            return this;
        }

        public override string ToString()
        {
            var response = new StringBuilder();
            response.Append($"HTTP/1.1 {StatusCode} {StatusText}");

            foreach (var header in Header)
            {
                response.Append($"{header.Key}: {header.Value}");
            }

            response.Append("\r\n");
            response.Append(Body);
            return response.ToString();
        }

        public byte[] ToBytes()
        {
            return Encoding.UTF8.GetBytes(ToString());
        }

        public static HttpResponse Ok(string body = "") =>
            new HttpResponse(200).SetBody(body);

        public static HttpResponse NotFound(string body = "Not Found") =>
            new HttpResponse(404).SetBody(body);

        public static HttpResponse InternalServerError(string body = "Internal Server Error") =>
            new HttpResponse(500).SetBody(body);

        public static HttpResponse BadRequest(string body = "Bad Request") =>
            new HttpResponse(400).SetBody(body);
    }
}
