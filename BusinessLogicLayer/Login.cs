namespace BusinessLogicLayer;

public class Login : IUserManagement
{
    private string _username;
    private string _password;

    public Login(string username, string password)
    {
        // Validierung schon im Kontruktor vorgenommen - Prüfe nach "NULL" und White spaces
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            throw new Exception("Username or password is empty");
        }
        else
        {
            _username = username;
            _password  = password;
        }
    }

    //incomplete
    public bool ManageData()
    {
        Console.WriteLine($"Sending: {_username} - {_password} to Data base!");
        return true;
    }
}