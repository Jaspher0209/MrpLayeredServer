using System.Text.Json;
using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using Models;
using HttpMethod = ApiPresentationLayer.Http.HttpMethod;

namespace ApiPresentationLayer.Endpoints;

internal class ProfileEndpoint : IHttpEndpoints
{
    private readonly IProfileService _profileService;

    public ProfileEndpoint(IProfileService profileService)
    {
        _profileService = profileService;
    }

    // verify if request endpoint is available
    public bool CanHandle(HttpRequest request)
    {
        // Split the request path in parts to examine "subrequests" (?)
        // since we do have:
        // /api/users/{id}/profile
        // /api/users{id}/ratings
        // /api/users/{id}/favorites

        var parts = request.Path.Split('/');

        if (parts.Length != 5)
            return false;

        if (parts[1] != "api" || parts[2] != "users")
            return false;

        if (!int.TryParse(parts[3], out _))
            return false;

        var subresource = parts[4];

        if (subresource == "profile")
        {
            return request.Method == HttpMethod.Get || request.Method == HttpMethod.Put;
        }

        if (subresource == "ratings")
        {
            return request.Method == HttpMethod.Get;
        }

        return false;
    }

    public HttpResponse Handle(HttpRequest request)
    {
        var parts = request.Path.Split('/');

        if (parts.Length != 5)
            throw new InvalidDataException();

        if (parts[1] != "api" || parts[2] != "users")
            throw new InvalidDataException();

        if (!int.TryParse(parts[3], out int userId))
            throw new InvalidDataException();

        var subresource = parts[4];

        if (subresource == "profile")
        {
            if (request.Method == HttpMethod.Get)
                return GetUserProfile(userId);


            if (request.Method == HttpMethod.Put)
                return UpdateUserProfile(userId, request);
        }

        if (subresource == "ratings")
        {
            if (request.Method == HttpMethod.Get)
                return GetUserRatings(userId);
        }

        throw new InvalidDataException();
    }

    // Send userprofile entry
    private HttpResponse GetUserProfile(int id)
    {
        try
        {
            var profile = _profileService.ViewProfile(id);

            if (profile == null)
            {
                throw new UserNotFoundException("User not found");
            }

            var json = JsonSerializer.Serialize(profile);

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = json
            };
        }
        catch (UserNotFoundException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = "User not found"
            };
        }
    }

    // Edit userprofile
    private HttpResponse UpdateUserProfile(int userId, HttpRequest request)
    {
        try
        {
            // Reject request if no payload was provided
            if (request.Body == null)
                throw new ArgumentNullException(nameof(request));

            // Convert incoming JSON payload into domain model
            var profile = JsonSerializer.Deserialize<UserProfile>(request.Body);
            if (profile == null)
                throw new JsonException("Invalid JSON Body");

            if (!_profileService.EditProfile(profile, userId))
            {
                return new HttpResponse
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Body = "Profile could not be updated."
                };
            }

            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = "Profile updated."
            };
        }
        catch (ArgumentException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
        catch (JsonException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Body = ex.Message
            };
        }
        catch (UserNotFoundException ex)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.BadRequest,
                Body = ex.Message
            };
        }
    }

    private HttpResponse GetUserRatings(int userId)
    {
        try
        {
            var ratingHistory = _profileService.ViewRatingHistory(userId);

            var json = JsonSerializer.Serialize(ratingHistory);
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.Ok,
                Body = json
            };
        }
        catch (RatingException)
        {
            return new HttpResponse
            {
                StatusCode = HttpStatusCode.NotFound,
                Body = "Rating not found"
            };
        }
    }
}