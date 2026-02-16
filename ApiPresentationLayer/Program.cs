
using ApiPresentationLayer.Endpoints;
using ApiPresentationLayer.Http;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.Login;
using BusinessLogicLayer.Services.Registration;
using DataAccessLayer;

namespace ApiPresentationLayer;

internal static class Program
{
    static void Main(string[] args)
    {
        string prefix = "http://localhost:8080/";
        
        // Business dependencies
        IValidateData registrationValidator = new RegistrationValidator();
        IValidateData loginValidator = new LoginValidator();
        ITokenGenerator tokenGenerator = new TokenGenerator();
        
        // Data dependencies
        IUserRepository repository = new UserRepository();
        
        // Registration service
        IRegistrationService registrationService = new RegistrationService(registrationValidator, repository);
        IHttpEndpoints registrationEndpoint = new RegistrationEndpoint(registrationService);
        
        // Login service
        ILoginService loginService = new LoginService(loginValidator, repository, tokenGenerator);
        IHttpEndpoints loginEndpoint = new LoginEndpoint(loginService);
        
        // List Endpoints
        List<IHttpEndpoints> endPointsList = [
            registrationEndpoint,
            loginEndpoint
        ];
        
        // HTTP Server
        var httpserver = new HttpServer(prefix,  endPointsList);
        httpserver.Start();
    }
}
