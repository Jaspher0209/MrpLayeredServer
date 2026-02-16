using System.Text.Json;
using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using Models;
using HttpMethod = ApiPresentationLayer.Http.HttpMethod;

namespace ApiPresentationLayer.Endpoints;

internal class RegistrationEndpoint : IHttpEndpoints
{
    private readonly IRegistrationService _registrationService;

    public RegistrationEndpoint(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }
    
    // Determines whether this endpoint is responsible for the incoming request
    public bool CanHandle(HttpRequest request)
    {
        var canHandle = request switch
        {
            { Method: HttpMethod.Post, Path: "/api/users/register" } => true,
            _ => false
        };
        return canHandle;
    }
    
    // Routes the request to the appropriate handler logic
    public HttpResponse Handle(HttpRequest request)
    {
        var response = request switch
        {
            //call method and pass request
            { Method: HttpMethod.Post, Path: "/api/users/register" } => InitRegistration(request),
            _ => throw new InvalidDataException()
        };
        return response;
    }
    
    // Initializes the registration process and maps HTTP to business logic
    private HttpResponse InitRegistration(HttpRequest request)
    {
        // Reject request if no payload was provided
        if (request.Body == null)
            throw new ArgumentNullException(nameof(request));
        
        // Delegate registration to business layer - business logic
        try
        {
            // Convert incoming JSON payload into domain model
            var credentials = JsonSerializer.Deserialize<Credentials>(request.Body);
            if (credentials == null)
                throw new JsonException("Invalid JSON Body");
            
            // Simple insertion into DB
            _registrationService.Registration(credentials);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Created,
                Body = $"Registration successful"
            };
        } catch (ArgumentNullException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "Request Body is empty..."
            };
        } catch (JsonException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "The input does not contain any JSON tokens."
            };
        } catch (ValidationException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        } catch (RegistrationException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
    }
}