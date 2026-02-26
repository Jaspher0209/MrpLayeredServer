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
        
        // verify path and their request-method: /api/ratings/{id}
        if (path.StartsWith("/api/ratings/"))
        {
            string idPart = path.Substring("/api/ratings/".Length);
            
            if (int.TryParse(idPart, out _))
            {
                if (request.Method == HttpMethod.Put ||  request.Method == HttpMethod.Delete)
                {
                    return true;
                }
            }
            
            var parts = idPart.Split('/');      // parts[0] = {id}, parts[1] = rate
            
            if (int.TryParse(parts[0], out _) && parts[1] == "like")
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
        
        // invoke methods depending on path and methods
        if (path.StartsWith("/api/ratings/"))
        {
            string idPart = path.Substring("/api/ratings/".Length);
            
            if (int.TryParse(idPart, out int ratingId))
            {
                if (request.Method == HttpMethod.Put)
                    return EditRating(ratingId,  request);
                if (request.Method == HttpMethod.Delete)
                    return DeleteRating(ratingId);
            }
            
            var parts = idPart.Split('/');      // parts[0] = {id}, parts[1] = rate
            
            if (int.TryParse(parts[0], out int id) && parts[1] == "like")
            {
                if (request.Method == HttpMethod.Post)
                    return LikeRating(id);
            }
        }
        throw new InvalidDataException("Route not supported.");
    }

    // Rate media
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
        }
        catch (ArgumentException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Something went wrong: {ex.Message}"
            };
        }
        catch (JsonException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Something went wrong: {ex.Message}"
            };
        }
        catch(RatingException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Failed: {ex.Message}"
            };
        }
    }
    
    // Like one rating
    private HttpResponse LikeRating(int mediaId)
    {
        try
        {
            var likedRating = _ratingService.LikeRating(mediaId);

            if (!likedRating)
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
                Body = "Rating liked"
            };
        }
        catch (RatingException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Failed: {ex.Message}"
            };
        }
    }

    // Delete one rating
    private HttpResponse DeleteRating(int mediaId)
    {
        try
        {
            var deletedRating = _ratingService.DeleteRating(mediaId);

            if (!deletedRating)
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
                Body = "Rating deleted"
            };
        }
        catch (RatingException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Failed: {ex.Message}"
            };
        }
    }

    // Edit rating
    private HttpResponse EditRating(int ratingId, HttpRequest request)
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

            bool ratingEdited = _ratingService.EditRating(ratingId, rating);

            if (!ratingEdited)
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
                Body = "Rating updated"
            };
        }
        catch (RatingException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = $"Failed: {ex.Message}"
            };
        }
    }
}