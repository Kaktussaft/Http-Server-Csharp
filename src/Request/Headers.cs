using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.Request
{
    public class Header
    {
        private static List<(string ContentType, string Value)> ContentTypes = new List<(string ContentType, string Value)>()
        {
            ("echo", "Content-Type: text/plain\r\n"),
            ("files", "Content-Type: application/octet-stream\r\n")
        };
        public string Host { get; set; }
        public int Port { get; set; }
        public string Path { get; set; }
        public string UserAgent { get; set; }
        public string ContentLength { get; set; } = "Content-Length: ";
        public string ContentType { get; set; } 
        public string Content { get; set; }
        public string Connection { get; set; }
        public Dictionary<string, string> AdditionalHeader { get; set; }
        public Header()
        {
            AdditionalHeader = new Dictionary<string, string>();
            Port = 80;
        }

        public Header ParseHeader(HttpRequest request, string[] lines)
        {
            var header = new Header();
            var requestLine = request.RequestLine;
            header.Path = requestLine.RequestTarget;
            int headerEndIndex = 1;

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrEmpty(lines[i]))
                {
                    headerEndIndex = i;
                    break;
                }

                var headerLine = lines[i];
                if (headerLine.Contains(':'))
                {
                    var headerParts = headerLine.Split(':', 2);
                    var headerName = headerParts[0].Trim().ToLowerInvariant();
                    var headerValue = headerParts[1].Trim();

                    header.GetHeaderSections(headerName, headerValue);
                }
            }
            header.SetHeaderContent(requestLine, header);
            return header;
        }

        private void SetHeaderContent(RequestLine requestLine, Header header)
        {
            var path = requestLine.RequestTarget;

            if (path == "/user-agent")
            {
                header.ContentType = "Content-Type: text/plain\r\n";
                header.Content = header.UserAgent ?? ""; 
                return;
            }

            var splitRequestTarget = GetContentTypeAndContent(path);

            if (splitRequestTarget == null)
                return;

            foreach(var type in ContentTypes)
            {
                if (type.ContentType.Contains(splitRequestTarget[0]))
                {
                    header.ContentType = type.Value;
                    header.Content = splitRequestTarget[1].Trim();
                }      
            }
        }

        private void GetHeaderSections(string name, string value)
        {
            switch (name)
            {
                case "host":
                    ParseHostHeader(value);
                    break;
                case "user-agent":
                    UserAgent = value;
                    break;
                case "content-type":
                    ContentType = value;
                    break;
                case "content-length":
                    ContentLength = value;
                    break;
                case "connection":
                    Connection = value;
                    break;
                default:
                    AdditionalHeader[name] = value;
                    break;
            }
        }

        private void ParseHostHeader(string hostValue)
        {
            if (string.IsNullOrEmpty(hostValue))
                return;

            var colonIndex = hostValue.LastIndexOf(':');
            if (colonIndex > 0 && colonIndex < hostValue.Length - 1)
            {
                Host = hostValue.Substring(0, colonIndex);
                if (int.TryParse(hostValue.Substring(colonIndex + 1), out int port))
                {
                    Port = port;
                }
            }
            else
            {
                Host = hostValue;
                Port = 80;
            }
        }

        private string[] GetContentTypeAndContent(string requestTarget)
        {
            var result = new string[2];
            requestTarget = requestTarget.Remove(0, 1);
            var index = requestTarget.IndexOf("/");
            if (index < 0)
                return null;

            result[0] = requestTarget.Substring(0, index); //ContentType
            result[1] = requestTarget.Substring(index + 1);//Content
            return result;
        }
    }
}
