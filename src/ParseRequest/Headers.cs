using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.ParseRequest
{
    public class Headers
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Path { get; set; }
        public string UserAgent { get; set; }
        public string ContentLength { get; set; } 
        public string ContentType { get; set; } 
        public Dictionary<string, string> AdditionalHeaders { get; set; }
        public Headers()
        {
            AdditionalHeaders = new Dictionary<string, string>();
            Port = 80;
        }

        public void ParseHeader(string name, string value)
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
                default:
                    AdditionalHeaders[name] = value;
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

        public string GetHeader(string name)
        {
            return name.ToLowerInvariant() switch
            {
                "host" => Host,
                "user-agent" => UserAgent,
                "content-type" => ContentType,
                _ => throw new NotImplementedException()
            };
        }
        public string GetFullHost()
        {
            return Port == 80 ? Host : $"{Host}:{Port}";
        }
    }
}
