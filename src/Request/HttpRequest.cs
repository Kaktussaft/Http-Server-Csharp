using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.Request
{
    public class HttpRequest
    {
        public RequestLine RequestLine { get; set; }
        public Header Header { get; set; }
        public string RequestBody { get; set; }

        public HttpRequest ParseRequest(string request)
        {
            var result = new HttpRequest();
            var lines = request.Split(new[] { "\r\n" }, StringSplitOptions.None);

            if (lines.Length == 0)
                throw new ArgumentException("Invalid HTTP request");

            result.RequestLine = new RequestLine().ParseRequestLine(lines[0]);
            result.Header = new Header().ParseHeader(result, lines);

            int bodyStartIndex = -1;
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrEmpty(lines[i]))
                {
                    bodyStartIndex = i + 1;
                    break;
                }
            }

            if (bodyStartIndex != -1 && bodyStartIndex < lines.Length)
            {
                var bodyLines = lines.Skip(bodyStartIndex).ToArray();
                result.RequestBody = string.Join("\r\n", bodyLines);
                result.RequestBody = result.RequestBody.TrimEnd('\r', '\n');

                if (string.IsNullOrEmpty(result.RequestBody))
                {
                    result.RequestBody = null;

                }
            }

            return result;
        }
    }
}
