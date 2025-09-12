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
            result.Header = new Header();
            result.Header.Path = result.RequestLine.RequestTarget;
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

                    result.Header.ParseHeader(headerName, headerValue);
                }
            }

            result.RequestBody = GetBody(result);

            if(result.RequestBody != null)
            {
                result.Header.ContentLength = result.RequestBody.Length.ToString();
            }
            
            //ToDo handle Body

            return result;
        }

        private string GetBody(HttpRequest httpRequest)
        {
            var header = httpRequest.Header;
            var requestLine = httpRequest.RequestLine;

            if(header.UserAgent != null)
            {
                return header.UserAgent;
            }
            if(requestLine.Body != null)
            {
                return requestLine.Body;
            }
            return null;
        }
    }
}
