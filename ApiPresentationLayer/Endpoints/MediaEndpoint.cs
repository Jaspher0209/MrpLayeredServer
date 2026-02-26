using System.Security.Authentication;
using System.Text.Json;
using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.UserStatementManagement;
using Models;
using HttpMethod = ApiPresentationLayer.Http.HttpMethod;

namespace ApiPresentationLayer.Endpoints;

internal class MediaEndpoint : IHttpEndpoints
{
    private readonly IMediaService _mediaService;
    private readonly IUserStateManager _userStateManager;

    public MediaEndpoint(IMediaService mediaService, IUserStateManager userStateManager)
    {
        _mediaService = mediaService;
        _userStateManager = userStateManager;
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
                    return DeleteMedia(id, request);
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

            // *** AUTHENTIFICATION STARTS HERE ***
            var tokenAuth = request.Headers.GetValueOrDefault("Authorization");

            if (tokenAuth == null)
                throw new AuthentificationException("Missing Authorization header");

            var token = tokenAuth.Split(' ')[1];

            var verification = _userStateManager.VerifyUserByTokenAndUserName(token);

            if (verification == null || verification.Token != token)
                throw new AuthentificationException("Authentification failed");

            // *** PASSING AUTHENTIFICATION ***

            // Convert incoming JSON payload into domain model
            var media = JsonSerializer.Deserialize<Media>(request.Body);
            if (media == null)
                throw new JsonException("Invalid JSON Body");

            // Simple insertion into DB
            _mediaService.NewMedia(media, verification.UserId);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Created,
                Body = $"New Media added!"
            };
        }
        catch (IndexOutOfRangeException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Body = $"Failed: No Token given"
            };
        }
        catch (AuthentificationException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Body = $"Failed: {ex.Message}"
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
    private HttpResponse DeleteMedia(int id, HttpRequest request)
    {
        try
        {
            // Authentification starts here
            var tokenAuth = request.Headers.GetValueOrDefault("Authorization");

            if (tokenAuth == null)
                throw new AuthenticationException("Missing Authorization header");

            var token = tokenAuth.Split(' ')[1];

            var verification = _userStateManager.VerifyUserByTokenAndUserName(token);

            if (verification == null || verification.Token != token)
                throw new AuthentificationException("Authentification failed");

            // *** PASSING AUTHENTIFICATION ***

            _mediaService.DeleteMedia(id, verification.UserId);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = "Media deleted successfully"
            };
        }
        catch (IndexOutOfRangeException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Body = $"Failed: No Token given"
            };
        }

        catch (AuthentificationException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Body = $"Failed: {ex.Message}"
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
            // Authentification starts here
            var tokenAuth = request.Headers.GetValueOrDefault("Authorization");

            if (tokenAuth == null)
                throw new AuthentificationException("Missing Authorization header");

            var token = tokenAuth.Split(' ')[1];

            var verification = _userStateManager.VerifyUserByTokenAndUserName(token);

            if (verification == null || verification.Token != token)
                throw new AuthentificationException("Authentification failed");

            // *** PASSING AUTHENTIFICATION ***

            // Reject request if no payload was provided
            if (request.Body == null)
                throw new ArgumentNullException(nameof(request));

            // Convert incoming JSON payload into domain model
            var media = JsonSerializer.Deserialize<Media>(request.Body);
            if (media == null)
                throw new JsonException("Invalid JSON Body");

            _mediaService.EditMedia(media, id, verification.UserId);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = "Media updated successfully"
            };
        }
        catch (IndexOutOfRangeException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Body = $"Failed: No Token given"
            };
        }
        catch (AuthentificationException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Body = $"Failed: {ex.Message}"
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

            int? releaseYear = int.TryParse(request.QueryParams.GetValueOrDefault("releaseYear"), out var year)
                ? year
                : null;

            int? ageRestriction = int.TryParse(request.QueryParams.GetValueOrDefault("ageRestriction"), out var age)
                ? age
                : null;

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
        }
        catch (FilterMediaException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = ex.Message
            };
        }
    }
}