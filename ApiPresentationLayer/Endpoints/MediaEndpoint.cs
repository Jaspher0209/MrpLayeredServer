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

    // Determines whether this endpoint is responsible for the incoming request
    public bool CanHandle(HttpRequest request)
    {
        var path = request.Path;

        // Collection: /api/media
        if (path == "/api/media")
        {
            if (request.Method == HttpMethod.Get || request.Method == HttpMethod.Post)
            {
                return true;
            }

            return false;
        }

        // Single media: /api/media/{id}
        if (path.StartsWith("/api/media/"))
        {
            string idPart = path.Substring("/api/media/".Length);

            if (int.TryParse(idPart, out _))
            {
                if (request.Method == HttpMethod.Get || request.Method == HttpMethod.Put ||
                    request.Method == HttpMethod.Delete)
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

        //Collection: /api/media
        if (path == "/api/media")
        {
            if (request.Method == HttpMethod.Get &&
                (request.QueryParams.ContainsKey("genre")
                 || request.QueryParams.ContainsKey("mediaType")
                 || request.QueryParams.ContainsKey("releaseYear")
                 || request.QueryParams.ContainsKey("ageRestriction")
                 || request.QueryParams.ContainsKey("rating")
                 || request.QueryParams.ContainsKey("sortBy")))
                return FilterMediaBy(request);

            if (request.Method == HttpMethod.Get && request.QueryParams.ContainsKey("title"))
                return GetMediaByTitle(request);

            if (request.Method == HttpMethod.Get)
                return GetAllMedia();

            if (request.Method == HttpMethod.Post)
                return CreateMedia(request);
        }

        //Single media: /api/media/{id}
        if (path.StartsWith("/api/media/"))
        {
            string idPart = path.Substring("/api/media/".Length);

            if (int.TryParse(idPart, out int id))
            {
                if (request.Method == HttpMethod.Get)
                    return GetMediaById(id);

                if (request.Method == HttpMethod.Put)
                    return UpdateMedia(id, request);

                if (request.Method == HttpMethod.Delete)
                    return DeleteMedia(id);
            }
        }

        throw new InvalidDataException("Route not supported.");
    }

    //Attempt to entry new media
    private HttpResponse CreateMedia(HttpRequest request)
    {
        // Delegate registration to business layer - business logic
        try
        {
            // Reject request if no payload was provided
            if (request.Body == null)
                throw new ArgumentNullException(nameof(request));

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
        }
        catch (ArgumentNullException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "Request Body is empty..."
            };
        }
        catch (JsonException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "The input does not contain any JSON tokens."
            };
        }
        catch (MediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
    }

    // Fetch Media by ID
    private HttpResponse GetMediaById(int id)
    {
        try
        {
            var media = _mediaService.GetSingleMedia(id);

            var json = JsonSerializer.Serialize(media);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = json
            };
        }
        catch (MediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
    }

    // Fetch entire list of medis
    private HttpResponse GetAllMedia()
    {
        try
        {
            var mediaList = _mediaService.GetAllMedias();

            if (mediaList == null || mediaList.Count == 0)
                throw new MediaException("Media list is empty");

            var json = JsonSerializer.Serialize(mediaList);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = json
            };
        }
        catch (MediaException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "Media list is empty..."
            };
        }
    }

    // Delete media by id
    private HttpResponse DeleteMedia(int id)
    {
        try
        {
            _mediaService.DeleteMedia(id);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = "Media deleted successfully"
            };
        }
        catch (MediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
    }

    // Edit media by id
    private HttpResponse UpdateMedia(int id, HttpRequest request)
    {
        try
        {
            // Reject request if no payload was provided
            if (request.Body == null)
                throw new ArgumentNullException(nameof(request));


            // Convert incoming JSON payload into domain model
            var media = JsonSerializer.Deserialize<Media>(request.Body);
            if (media == null)
                throw new JsonException("Invalid JSON Body");

            _mediaService.EditMedia(media, id);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = "Media updated successfully"
            };
        }
        catch (ArgumentNullException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "Media list is empty..."
            };
        }
        catch (JsonException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = "The input does not contain any JSON tokens."
            };
        }
        catch (MediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
    }

    // Search media by title
    private HttpResponse GetMediaByTitle(HttpRequest request)
    {
        try
        {
            var title = request.QueryParams.GetValueOrDefault("title");
            
            var list = _mediaService.GetMediasByTitle(title!);

            var json = JsonSerializer.Serialize(list);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = json
            };
        }
        catch (SearchMediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
        catch (JsonException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
    }

    private HttpResponse FilterMediaBy(HttpRequest request)
    {
        try
        {
            var genre = request.QueryParams.GetValueOrDefault("genre");
            
            var mediaType = request.QueryParams.GetValueOrDefault("mediaType");

            int? releaseYear = int.TryParse(request.QueryParams.GetValueOrDefault("releaseYear"), out var year) ? year : null;

            int? ageRestriction = int.TryParse(request.QueryParams.GetValueOrDefault("ageRestriction"), out var age) ? age : null;

            int? rating = int.TryParse(request.QueryParams.GetValueOrDefault("rating"), out var r) ? r : null;

            var sortBy = request.QueryParams.GetValueOrDefault("sortBy");

            var list = _mediaService.FilterMediaBy(genre, mediaType, releaseYear, ageRestriction, rating, sortBy);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = JsonSerializer.Serialize(list)
            };
        }
        catch (JsonException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        } catch (FilterMediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
    }
}