using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using codecrafters_http_server.src.ParseRequest;
using System.Threading.Tasks;

namespace codecrafters_http_server.src
{
    public class HttpResponse
    {
        private static List<string> ContentTypes = new List<string>()
        {
            ("echo"),
            ("user-agent"),
            ("files"),
            ("/")
        };
        public int StatusCode { get; private set; }
        public string StatusText { get; private set; }
        public Dictionary<string, string> Header { get; private set; }
        public string Body { get; private set; }
        public string ContentType { get; set; }
        public string ContentLenght { get; set; }

        public HttpResponse()
        {
            Header = new Dictionary<string, string>();
            Body = string.Empty;
        }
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

        public byte[] GetResponse(HttpRequest request, string? filesdirectory)
        {
            var response = new StringBuilder();
            Header = new Dictionary<string, string>();

            var body = HandleResponseBody(request, filesdirectory);
            StatusCode = GetStatusCode(request, filesdirectory, body);
            StatusText = GetStatusText(StatusCode);
    
            response.Append($"HTTP/1.1 {StatusCode} {StatusText}");

            foreach (var header in Header)
            {
                response.Append($"{header.Key}: {header.Value}");
            }

            if (StatusCode == 200 && body != null)
            {
                response.Append("\r\n");
                Body = body;
                var contentLenght = string.Join("",[request.Header.ContentLength, Body.Length.ToString()]);
                response.Append(request.Header.ContentType);
                response.Append(contentLenght);
            }

            response.Append("\r\n\r\n");
            response.Append(Body);
            string responseString = response.ToString();
            Console.WriteLine(responseString);
            return Encoding.UTF8.GetBytes(response.ToString());
        }

        private string HandleResponseBody(HttpRequest request, string fileDirectory)
        {
            var path = request.Header.Path;


            if (path.StartsWith("/files/"))
            {
                string fileName = path.Substring("/files/".Length);

                if (string.IsNullOrEmpty(fileDirectory))
                {
                    return null;
                }

                string filePath = Path.Combine(fileDirectory, fileName);

                if (File.Exists(filePath))
                {
                    try
                    {
                        return File.ReadAllText(filePath);
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }

            if (path.StartsWith("/echo/"))
            {
                return path.Substring("/echo/".Length);
            }

            if (path == "/user-agent")
            {
                return request.Header.UserAgent ?? "";
            }

            return null;
        }

        private int GetStatusCode(HttpRequest request, string? filesdirectory, string body)
        {
            var path = request.Header.Path;

            if (path == "/" || path.StartsWith("/echo/") || path == "/user-agent")
            {
                return 200;
            }

            if (path.StartsWith("/files/"))
            {
                return body != null ? 200 : 404;
            }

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
    }
}
