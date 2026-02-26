
using ApiPresentationLayer.Endpoints;
using ApiPresentationLayer.Http;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.Login;
using BusinessLogicLayer.Services.Logout;
using BusinessLogicLayer.Services.MediaEntries;
using BusinessLogicLayer.Services.Profile;
using BusinessLogicLayer.Services.RatingServices;
using BusinessLogicLayer.Services.Registration;
using BusinessLogicLayer.UserStatementManagement;
using DataAccessLayer;
using Models;

namespace ApiPresentationLayer;

internal static class Program
{
    static void Main(string[] args)
    {
        string prefix = "http://localhost:8080/";
        string connectionString = "Host=localhost;Port=5432;Username=myuser;Password=mypassword;Database=mydatabase";
        
        // Data dependencies
        IDBConnect dbConnection = new DbConnect(connectionString);
        IUserRepository userRepository = new UserRepository(dbConnection);
        IMediaRepository mediaRepository = new MediaRepository(dbConnection);
        IProfileRepository profileRepository = new ProfileRepository(dbConnection);
        IRatingRepository ratingRepository = new RatingRepository(dbConnection);
        
        // Business dependencies
        IValidateData registrationValidator = new RegistrationValidator();
        IValidateData loginValidator = new LoginValidator();
        ITokenGenerator tokenGenerator = new TokenGenerator();
        IUserStateManager verificator = new UserVerificator(userRepository);
        ICalculateAverageMediaRating averageMediaRatingCalculator = new CalculateAverageRatingMedia(mediaRepository, ratingRepository);
        IMediaSearcher mediaSearcher = new MediaSearcher(mediaRepository);
        IMediaFilter mediaFilter = new MediaFilter(mediaRepository);
        
        // Registration service
        IRegistrationService registrationService = new RegistrationService(registrationValidator, userRepository);
        IHttpEndpoints registrationEndpoint = new RegistrationEndpoint(registrationService);
        
        // Login service
        ILoginService loginService = new LoginService(loginValidator, userRepository, tokenGenerator);
        IHttpEndpoints loginEndpoint = new LoginEndpoint(loginService);
        
        // Logout service
        ILogoutService logoutService = new LogoutService(userRepository);
        IHttpEndpoints logoutEndpoint = new LogoutEndpoint(logoutService);
        
        // Profile service
        IProfileService profileService = new ProfileService(profileRepository, ratingRepository);
        IHttpEndpoints profileEndpoint = new ProfileEndpoint(profileService);
        
        // Media service
        IMediaService mediaService = new MediaService(mediaRepository, averageMediaRatingCalculator, mediaSearcher, mediaFilter);
        IHttpEndpoints mediaEndpoint = new MediaEndpoint(mediaService, verificator);
        
        // Rating service
        IRatingService ratingService = new RatingService(ratingRepository, mediaService);
        IHttpEndpoints ratingEndpoint = new RatingEndpoint(ratingService);
        
        // List Endpoints
        List<IHttpEndpoints> endPointsList = [
            registrationEndpoint,
            loginEndpoint,
            logoutEndpoint,
            mediaEndpoint,
            profileEndpoint,
            ratingEndpoint
        ];
        
        for (int i = 0; i < 10; i++)
        {
            // HTTP Server
            var httpserver = new HttpServer(prefix,  endPointsList);
            httpserver.Start();
        }
        
    }
}
