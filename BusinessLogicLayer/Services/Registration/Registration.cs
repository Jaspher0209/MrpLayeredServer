using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer;

public class Registration : IUserManagement
{
    private string _username, _password;
    IValidateData _dataValidator = new RegistrationValidator();

    public Registration(string username, string password)
    {
        // Validierung durch "_dataValidator" im Konstruktor übernommen
        if (_dataValidator.UsernameIsOkay(username) && _dataValidator.PasswordIsOkay(password))
        {
            _username = username;
            _password = password;
        } else
        {
            throw new RegistrationException("Benutzername und Passwort sind leer!");
        }
    }

    //incomplete
    public bool ManageData()
    {
        //Logics
        return true;
    }
}