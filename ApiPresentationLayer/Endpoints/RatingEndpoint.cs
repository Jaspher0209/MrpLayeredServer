using System.Text.Json;
using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using Models;
using HttpMethod = ApiPresentationLayer.Http.HttpMethod;
namespace ApiPresentationLayer.Endpoints;

internal class RatingEndpoint : IHttpEndpoints
{
    private readonly IRatingService _ratingService;
    
    public RatingEndpoint(IRatingService ratingService)
    {
        _ratingService = ratingService;
    }
    
    public bool CanHandle(HttpRequest request)
    {
        var path = request.Path;
        
        // Single media: /api/media/{id}
        if (path.StartsWith("/api/media/"))
        {
            string idPart = path.Substring("/api/media/".Length);
            var parts = idPart.Split('/');      // parts[0] = {id}, parts[1] = rate
            
            if (int.TryParse(parts[0], out _) && parts[1] == "rate")
            {
                if (request.Method == HttpMethod.Post)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public HttpResponse Handle(HttpRequest request)
    {
        var path = request.Path;
        
        // Single media: /api/media/{id}
        if (path.StartsWith("/api/media/"))
        {
            string idPart = path.Substring("/api/media/".Length);
            var parts = idPart.Split('/');      // parts[0] = {id}, parts[1] = rate
            
            if (int.TryParse(parts[0], out int id) && parts[1] == "rate")
            {
                if (request.Method == HttpMethod.Post)
                    return RateMedia(request, id);
            }
        }
        throw new InvalidDataException("Route not supported.");
    }

    private HttpResponse RateMedia(HttpRequest request, int mediaId)
    {
        try
        {
            // Reject request if no payload was provided
            if (request.Body == null)
                throw new ArgumentNullException(nameof(request));
            
            // Convert incoming JSON payload into domain model
            var rating = JsonSerializer.Deserialize<Rating>(request.Body);
            if (rating == null)
                throw new JsonException("Invalid JSON Body");

            var mediaRated = _ratingService.CreateRating(rating, mediaId);
            
            if (!mediaRated)
            {
                return new HttpResponse
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Body = "Something went wrong"
                };
            }

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Created,
                Body = "Rating submitted"
            };
        } catch(RatingException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Failed: {ex.Message}"
            };
        }
    }
}