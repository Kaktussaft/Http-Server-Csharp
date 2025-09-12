using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codecrafters_http_server.src.Response
{
    public class FileRequestHandler : IRequestHandler
    {
        private readonly string _path;
        private readonly HttpMethod _method;
        private readonly string _requestBody;
        private readonly string? _filesDirectory;

        public FileRequestHandler(string path, HttpMethod method, string requestBody, string? filesDirectory)
        {
            _path = path;
            _method = method;
            _requestBody = requestBody;
            _filesDirectory = filesDirectory;
        }

        public RequestResult Handle()
        {
            string fileName = _path.Substring("/files/".Length);

            if (string.IsNullOrEmpty(_filesDirectory))
            {
                return new RequestResult { StatusCode = 404 };
            }

            string filePath = Path.Combine(_filesDirectory, fileName);

            if (_method == HttpMethod.Get)
            {
                if (File.Exists(filePath))
                {
                    return new RequestResult
                    {
                        StatusCode = 200,
                        Body = File.ReadAllText(filePath),
                        ContentType = "application/octet-stream"
                    };
                }
                return new RequestResult { StatusCode = 404 };
            }

            if (_method == HttpMethod.Post)
            {
                File.WriteAllText(filePath, _requestBody);
                return new RequestResult
                {
                    StatusCode = 201,
                    //Body = _requestBody,
                    //ContentType = "application/octet-stream"
                };
            }

            return new RequestResult { StatusCode = 405 };
        }
    }
}
