using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ApiPresentationLayer.Http.HttpModels;


namespace ApiPresentationLayer.Http;

internal static class HttpListenerExtension
    {
        //prepare request and put data into for (simple handling) HttpRequest-object
        public static HttpRequest ToHttpRequest(this HttpListenerRequest request)
        {
            var headers = request.Headers.AllKeys
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .ToDictionary(key => key!, key => request.Headers[key] ?? "");

            var queryParams = request.QueryString.AllKeys
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .ToDictionary(key => key!, key => request.QueryString[key] ?? "");

            return new HttpRequest
            {
                Method = HttpMethodUtitities.GetMethod(request.HttpMethod),
                Path = request.Url?.AbsolutePath ?? throw new InvalidDataException("Request URL is null"),
                QueryParams = queryParams,
                Headers = headers,
                Body = new StreamReader(request.InputStream).ReadToEnd()
            };
        }

        //Handle Responses
        public static void HandleResponse(HttpResponse response, HttpListenerContext context)
        {
            //prepare the response to output through stream to client
            context.Response.StatusCode = (int)response.StatusCode;
            string responseStr = $"{context.Response.StatusCode} ({response.StatusCode})\n{response.Body}";          //prepare the string for showing the message
            var buffer = System.Text.Encoding.UTF8.GetBytes(responseStr);                                                           //buffer preparing for string
            context.Response.ContentLength64 = buffer.Length;                                                                       //Gets or sets the number of bytes in the body data included in the response.

            //create an output stream to client
            var output = context.Response.OutputStream;
            output.Write(buffer, 0, buffer.Length);
            output.Close();
        }
    }