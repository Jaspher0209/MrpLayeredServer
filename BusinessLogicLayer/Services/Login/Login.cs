using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using DataAccessLayer;

namespace BusinessLogicLayer;

public class Login : IUserManagement
{
    private string _username, _password;
    IValidateData _dataValidator = new LoginValidator();
    IUserRepository  _userRepository = new UserRepository();

    public Login(string username, string password)
    {
        // Validierung durch "_dataValidator" im Konstruktor übernommen
        if (_dataValidator.UsernameIsOkay(_username) && _dataValidator.PasswordIsOkay(password))
        {
            _username = username;
            _password  = password;
        }
        else
        {
            throw new ValidationException("Username or password is empty");
        }
    }

    //incomplete
    public bool ManageData()
    {
        //Logics
        Console.WriteLine($"Data received: {_username} - {_password}");
        return true;
    }
}