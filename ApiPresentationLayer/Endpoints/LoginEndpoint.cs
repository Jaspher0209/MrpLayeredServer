using System.Text.Json;
using ApiPresentationLayer.Http;
using ApiPresentationLayer.Http.HttpModels;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using Models;
using HttpMethod = ApiPresentationLayer.Http.HttpMethod;

namespace ApiPresentationLayer.Endpoints
{
    internal class LoginEndpoint : IHttpEndpoints
    {
        private readonly ILoginService _loginService;
        
        public LoginEndpoint(ILoginService loginService)
        {
            _loginService = loginService;
        }
        
        // Determines whether this endpoint is responsible for the incoming request
        public bool CanHandle(HttpRequest request)
        {
            var canHandle = request switch
            {
                { Method: HttpMethod.Post, Path: "/api/users/login" } => true,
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
                { Method: HttpMethod.Post, Path: "/api/users/login" } => InitLogin(request),
                _ => throw new InvalidDataException()
            };
            return response;
        }

        // Initializes the registration process and maps HTTP to business logic
        private HttpResponse InitLogin(HttpRequest request)
        {
            // Reject request if no payload was provided
            if (request.Body == null)
                throw new ArgumentNullException(nameof(request));

            try
            {
                // Convert incoming JSON payload into domain model
                var credentials = JsonSerializer.Deserialize<Credentials>(request.Body);
                if (credentials == null)
                    throw new JsonException("Invalid JSON Body");

                // Create and check for login
                var token = _loginService.Login(credentials);
                if(token == null)
                    throw new LoginException("Login Failed");
                
                return new HttpResponse
                {
                    StatusCode = HttpStatusCode.Created,
                    Body = $"{credentials.username} {token}" //<---- hier kommt der token hinein
                };
            }
            catch (ArgumentNullException)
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
                    Body =  ex.Message
                };
            } catch (LoginException ex)
            {
                return new HttpResponse
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Body =  ex.Message
                };
            }
        }
    }
}

