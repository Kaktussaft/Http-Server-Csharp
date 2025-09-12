using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.ParseRequest
{
    public class RequestLine
    {
        public HttpMethod HttpMethod { get; set; }
        public string RequestTarget { get; set; }
        public string Body { get; set; }
        public string HttpVersion { get; set; }

        public RequestLine ParseRequestLine(string requestLine)
        {
            var result = new RequestLine();
            var splitRequest = requestLine.Split(' ');

            if (splitRequest.Length != 3)
                throw new ArgumentException("Invalid request line format");

            var httpMethod = splitRequest[0];
            result.RequestTarget = splitRequest[1];
            result.Body = GetBody(splitRequest[1]);
            result.HttpVersion = splitRequest[2];
            result.HttpMethod = httpMethod switch
            {
                "GET" => HttpMethod.Get,
                "POST" => HttpMethod.Post,
                "PUT" => HttpMethod.Put,
                "DELETE" => HttpMethod.Delete,
                _ => throw new NotImplementedException()
            };

            return result;
        }

        private string GetBody(string request)
        {
            var result = request;
            result = result.Remove(0, 1);
            var index = result.IndexOf("/");
            if (index < 0)
                return null;

            result = result.Remove(0,index+1);
            return result;
        }
    }
}