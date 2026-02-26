using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.UserStatementManagement;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.Login;

public class LoginService : ILoginService
{
    // To stick to SOLID - Class LoginService orchestrate every Class/Interfaces inorder to keep SOLID stable
    private readonly IValidateData _dataValidator;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IUserRepository _userRepository;
    
    public LoginService(IValidateData validator, IUserRepository repository, ITokenGenerator tokenGenerator)
    {
        _dataValidator = validator;
        _tokenGenerator = tokenGenerator;
        _userRepository = repository;
    }
    
    // Login Business Logic
    public string? Login(Credentials credentials)
    {
        // Validate data
        if (_dataValidator.UsernameIsNotOkay(credentials.username) || _dataValidator.PasswordIsNotOkay(credentials.password))
            throw new ValidationException("Username or password are empty or invalid!");

        // Credentials should match with Database
        var userId = _userRepository.GetUserByUserNameAndPassword(credentials);

        if (userId == null)
            throw new LoginException("Wrong credentials");

        string? token = _tokenGenerator.GenerateToken();
        if(token == null)
            throw new LoginException("Something went wrong generating token");
        
        // Insert Token into DB after logging in
        _userRepository.InsertToken(credentials.username, userId.Value, token);
        
        // Generate Token
        return token;
    }
}