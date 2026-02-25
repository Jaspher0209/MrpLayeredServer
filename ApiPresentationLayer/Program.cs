
using ApiPresentationLayer.Endpoints;
using ApiPresentationLayer.Http;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.Login;
using BusinessLogicLayer.Services.MediaEntries;
using BusinessLogicLayer.Services.Profile;
using BusinessLogicLayer.Services.RatingServices;
using BusinessLogicLayer.Services.Registration;
using DataAccessLayer;

namespace ApiPresentationLayer;

internal static class Program
{
    static void Main(string[] args)
    {
        string prefix = "http://localhost:8080/";
        string connectionString = "Host=localhost;Port=5432;Username=myuser;Password=mypassword;Database=mydatabase";
        
        // Data dependencies
        IDBConnect dbConnection = new DbConnect(connectionString);
        IUserRepository repository = new UserRepository(dbConnection);
        IMediaRepository mediaRepository = new MediaRepository(dbConnection);
        IProfileRepository profileRepository = new ProfileRepository(dbConnection);
        IRatingRepository ratingRepository = new RatingRepository(dbConnection);
        
        // Business dependencies
        IValidateData registrationValidator = new RegistrationValidator();
        IValidateData loginValidator = new LoginValidator();
        ITokenGenerator tokenGenerator = new TokenGenerator();
        ICalculateAverageMediaRating averageMediaRatingCalculator = new CalculateAverageRatingMedia(mediaRepository, ratingRepository);
        IMediaSearcher mediaSearcher = new MediaSearcher(mediaRepository);
        IMediaFilter mediaFilter = new MediaFilter(mediaRepository);
        
        // Registration service
        IRegistrationService registrationService = new RegistrationService(registrationValidator, repository);
        IHttpEndpoints registrationEndpoint = new RegistrationEndpoint(registrationService);
        
        // Login service
        ILoginService loginService = new LoginService(loginValidator, repository, tokenGenerator);
        IHttpEndpoints loginEndpoint = new LoginEndpoint(loginService);
        
        // Profile service
        IProfileService profileService = new ProfileService(profileRepository, ratingRepository);
        IHttpEndpoints profileEndpoint = new ProfileEndpoint(profileService);
        
        // Media service
        IMediaService mediaService = new MediaService(mediaRepository, averageMediaRatingCalculator, mediaSearcher, mediaFilter);
        IHttpEndpoints mediaEndpoint = new MediaEndpoint(mediaService);
        
        // Rating service
        IRatingService ratingService = new RatingService(ratingRepository, mediaService);
        IHttpEndpoints ratingEndpoint = new RatingEndpoint(ratingService);
        
        // List Endpoints
        List<IHttpEndpoints> endPointsList = [
            registrationEndpoint,
            loginEndpoint,
            mediaEndpoint,
            profileEndpoint,
            ratingEndpoint
        ];
        
        // HTTP Server
        var httpserver = new HttpServer(prefix,  endPointsList);
        httpserver.Start();
    }
}
