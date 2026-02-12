namespace BusinessLogicLayer;

public class Login : IUserManagement
{
    private string _username, _password;
    IValidateData _dataValidator = new LoginValidator();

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
            throw new Exception("Username or password is empty");
        }
    }

    //incomplete
    public bool ManageData()
    {
        //Logics
        return true;
    }
}