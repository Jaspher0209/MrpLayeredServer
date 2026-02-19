using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.Registration;

// Handles user registration workflow (validation + persistence)
public class RegistrationService : IRegistrationService
{
    // To stick to SOLID - Class RegistrationService orchestrate every Class/Interfaces inorder to keep SOLID stable
    private readonly IValidateData _dataValidator;
    private readonly IUserRepository _userRepository;

    public RegistrationService(IValidateData validator, IUserRepository repository)
    {
        _dataValidator = validator;
        _userRepository = repository;
    }
    
    public void Registration(Credentials credentials)
    {
        // Check for Validation
        if (_dataValidator.UsernameIsNotOkay(credentials.username) || _dataValidator.PasswordIsNotOkay(credentials.password))
        {
            throw new ValidationException("Username or password are empty or invalid!");
        }
        
        // DEBUG
        Console.WriteLine($"Data received: {credentials.username} - {credentials.password}");

        // Validates if username exists
        if (_userRepository.GetByUsername(credentials.username) != null)
        {
            throw new ValidationException("Username already exists!");
        }
        
        // Attempt to insert new User (DataBaseLayer is not finished)
        if (!_userRepository.InsertUser(credentials.username, credentials.password))
        {
            throw new RegistrationException("registration failed...");
        }
    }
}