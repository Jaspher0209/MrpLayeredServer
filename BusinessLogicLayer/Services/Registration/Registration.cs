using System;
using BusinessLogicLayer.Exceptions;
using DataAccessLayer;

namespace BusinessLogicLayer;

public class Registration : IUserManagement
{
    private string _username, _password;
    IValidateData _dataValidator = new RegistrationValidator();
    IUserRepository  _userRepository = new UserRepository();

    public Registration(string username, string password)
    {
        // Validierung durch "_dataValidator" im Konstruktor übernommen
        if (_dataValidator.UsernameIsOkay(username) && _dataValidator.PasswordIsOkay(password))
        {
            _username = username;
            _password = password;
        } else
        {
            throw new ValidationException("Benutzername und Passwort sind leer oder ungueltig!");
        }
    }

    //incomplete
    public bool ManageData()
    {
        //Logics
        Console.WriteLine($"Data received: {_username} - {_password}");
        if (_userRepository.insertUser(_username, _password) is false)
        {
            throw new RegistrationException("Fehler in der Registrierung");
        }
        return true;
    }
}