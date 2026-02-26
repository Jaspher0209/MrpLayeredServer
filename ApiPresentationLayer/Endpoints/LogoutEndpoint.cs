using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;

using HttpMethod = ApiPresentationLayer.Http.HttpMethod;
namespace ApiPresentationLayer.Endpoints;

internal class LogoutEndpoint : IHttpEndpoints
{
    private readonly ILogoutService _logoutService;
        
    public LogoutEndpoint(ILogoutService loginService)
    {
        _logoutService = loginService;
    }
        
    // Determines whether this endpoint is responsible for the incoming request
    public bool CanHandle(HttpRequest request)
    {
        var path = request.Path;
        
        // Logout: /api/users/logout/{id}
        if (path.StartsWith("/api/users/logout/"))
        {
            string idPart = path.Substring("/api/users/logout/".Length);

            if (int.TryParse(idPart, out _))
            {
                if (request.Method == HttpMethod.Delete)
                {
                    return true;
                }
            }
        }
        return false;
    }
        
    // Routes the request to the appropriate handler logic
    public HttpResponse Handle(HttpRequest request)
    {
        var path = request.Path;
        
        if (path.StartsWith("/api/users/logout/"))
        {
            string idPart = path.Substring("/api/users/logout/".Length);

            if (int.TryParse(idPart, out int id))
            {
                if (request.Method == HttpMethod.Delete)
                    return LogoutUser(id);
            }
        }
        throw new InvalidDataException("Route not supported.");
    }

    private HttpResponse LogoutUser(int id)
    {
        try
        {
            _logoutService.Logout(id);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = "Logout successful"
            };
        }
        catch (LogoutException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
    }
}