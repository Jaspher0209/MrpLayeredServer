using System.Text.Json;
using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using Models;
using HttpMethod = ApiPresentationLayer.Http.HttpMethod;
namespace ApiPresentationLayer.Endpoints;

internal class MediaEndpoint : IHttpEndpoints
{
    private readonly IMediaService _mediaService;

    public MediaEndpoint(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }
    
    public bool CanHandle(HttpRequest request)
    {
        var path = request.Path;
        
        int lastSlash = path.LastIndexOf('/');
        string idString = path.Substring(lastSlash + 1);
        int id = int.Parse(idString);
        
        //bei can handle kann ich alles abschneiden was nach /media kommt und nach media überprüfen
        //bei Handle() soll ich dann die genaue gewünschte service abfragen (Funktionen)
        var canHandle = request switch
        {
            { Method: HttpMethod.Post, Path: "/api/media" } => true,
           //{ Method: HttpMethod.Get, Path: $"/api/media/{id}" } => true,
            _ => false
        };
        return canHandle;
    }

    public HttpResponse Handle(HttpRequest request)
    {
        var response = request switch
        {
            //call method and pass request
            { Method: HttpMethod.Post, Path: "/api/media" } => CreateMedia(request),
            //{ Method: HttpMethod.Get, Path: "/api/media/ID" } => CreateMedia(request),
            _ => throw new InvalidDataException()
        };
        return response;
    }

    private HttpResponse CreateMedia(HttpRequest request)
    {
        // Reject request if no payload was provided
        if (request.Body == null)
            throw new ArgumentNullException(nameof(request));
        
        // Delegate registration to business layer - business logic
        try
        {
            // Convert incoming JSON payload into domain model
            var media = JsonSerializer.Deserialize<Media>(request.Body);
            if (media == null)
                throw new JsonException("Invalid JSON Body");
            
            
            // Simple insertion into DB
            _mediaService.NewMedia(media);
            
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Created,
                Body = $"New Media added!"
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
        } catch (MediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
    }
    
    /*
    private HttpResponse GetSingleMedia(HttpRequest request)
    {
        // Reject request if no payload was provided
        if (request.Body == null)
            throw new ArgumentNullException(nameof(request));
        
        // Delegate registration to business layer - business logic
        try
        {
            // Convert incoming JSON payload into domain model
            var media = JsonSerializer.Deserialize<Media>(request.Body);
            if (media == null)
                throw new JsonException("Invalid JSON Body");
            
            
            // Simple insertion into DB
            _mediaService.NewMedia(media);
            
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Created,
                Body = $"New Media added!"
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
        } catch (MediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
    }
    
    */
}