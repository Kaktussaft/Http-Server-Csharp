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
        public Headers Headers { get; set; }
        public string RequestBody { get; set; }

        public HttpRequest ParseRequest(string request)
        {
            var result = new HttpRequest();
            var lines = request.Split(new[] { "\r\n" }, StringSplitOptions.None);

            if (lines.Length == 0)
                throw new ArgumentException("Invalid HTTP request");

            result.RequestLine = new RequestLine().ParseRequestLine(lines[0]);
            result.Headers = new Headers();
            result.Headers.Path = result.RequestLine.RequestTarget;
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

                    result.Headers.ParseHeader(headerName, headerValue);
                }
            }
            if(result.RequestLine.Body != null)
            {
                result.RequestBody = result.RequestLine.Body;
                result.Headers.ContentLength = result.RequestBody.Length.ToString();
            }
            
            //ToDo handle Body

            return result;
        }
    }
}
