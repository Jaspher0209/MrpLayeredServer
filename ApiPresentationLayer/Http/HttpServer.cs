using System.Net;
using ApiPresentationLayer.Http.HttpModels;
using HttpStatusCode = ApiPresentationLayer.Http.HttpModels.HttpStatusCode;

namespace ApiPresentationLayer.Http;

internal class HttpServer
{
    private readonly IEnumerable<IHttpEndpoints> _endpoints;
    private readonly HttpListener _listener;
    private bool _isRunning;
    
    public HttpServer(string prefix, IEnumerable<IHttpEndpoints> endpoint)
    {
        _endpoints = endpoint;
        _listener = new HttpListener();
        _listener.Prefixes.Add(prefix);
        
        _isRunning = false;
    }
    
    //start server and load requests (also called here as context)
    public void Start()
    {
        _isRunning = true;
        _listener.Start();

        while (_isRunning)
        {
            var context = _listener.GetContext();
            HandleRequest(context);
        }
    }
    
    // Stop Server
    private void Stop()
    {
        _isRunning = false;
        _listener.Stop();
    }

    // Handle incoming request
    private void HandleRequest(HttpListenerContext context)
    {
        HttpResponse response;

        try
        {
            var request = context.Request.ToHttpRequest();
            var endpoint = _endpoints.FirstOrDefault(endpoint => endpoint.CanHandle(request));
            
            if (endpoint == null)
            { 
                throw new InvalidDataException("No endpoint found for the request");
            }
            else
            {
                //assign response variable from Handle() of given endpoint
                response = endpoint.Handle(request);
            }
        }
        catch (InvalidDataException)
        {
            response = new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest
            };
        }
        
        HttpListenerExtension.HandleResponse(response, context);
        Stop();
    }
}