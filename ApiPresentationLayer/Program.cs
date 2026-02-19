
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
        string connectionString = "Host=localhost;Port=5432;Username=myuser;Password=mypassword;Database=mydatabase";
        
        // Business dependencies
        IValidateData registrationValidator = new RegistrationValidator();
        IValidateData loginValidator = new LoginValidator();
        ITokenGenerator tokenGenerator = new TokenGenerator();
        
        // Data dependencies
        IDBConnect dbConnection = new DBConnect(connectionString);
        IUserRepository repository = new UserRepository(dbConnection);
        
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
