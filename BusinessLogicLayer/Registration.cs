using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer;

public class Registration : IUserManagement
{
    private string _username, _password;

    public Registration(string name, string password)
    {
        // Validierung schon im Kontruktor vorgenommen - Prüfe nach "NULL" und White spaces
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
        {
            throw new RegistrationException("Benutzername und Passwort sind leer!");
        } else
        {
            _username = name;
            _password = password;
            Console.WriteLine("Data received.");
        }
    }

    //incomplete
    public bool ManageData()
    {
        Console.WriteLine($"Sending: {_username} - {_password} to Data base!");
        return true;
    }
}