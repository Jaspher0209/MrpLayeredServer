using System.Net;
using ApiPresentationLayer.Http.HttpModels;

namespace ApiPresentationLayer.Http;

public class HttpServer
{
    private readonly HttpListener _listener;
    private bool _isRunning;
    
    public HttpServer(string prefix)
    {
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
    
    public void Stop()
    {
        _isRunning = false;
        _listener.Stop();
    }

    public void HandleRequest(HttpListenerContext context)
    {
        HttpResponse response;

        try
        {
            var request = context.Request.ToHttpRequest();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        

    }

}