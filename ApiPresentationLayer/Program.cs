using ApiPresentationLayer.Http;
using BusinessLogicLayer;
using BusinessLogicLayer.Exceptions;

namespace ApiPresentationLayer;

class Program
{
    static void Main(string[] args)
    {
        string prefix = "http://localhost:8080/";
        
        HttpServer httpserver = new HttpServer(prefix);
        httpserver.Start();
    }
}