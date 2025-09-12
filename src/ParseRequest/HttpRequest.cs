using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.ParseRequest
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
            result.RequestBody = result.Header.Content;

            return result;
        }
    }
}
