namespace BusinessLogicLayer;

public class Registration : IUserManagement
{
    private string _name, _email, _password;

    public Registration(string name, string email, string password)
    {
        // Validierung schon im Kontruktor vorgenommen - Prüfe nach "NULL" und White spaces
        if (string.IsNullOrWhiteSpace(name)|| string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentNullException("Felder müssen ausgefüllt werden!");
        } else
        {
            _name = name;
            _email = email;
            _password = password;
            Console.WriteLine("Data received.");
        }
    }

    //incomplete
    public bool ManageData()
    {
        Console.WriteLine($"Sending: {_email} - {_name} - {_password} to Data base!");
        return true;
    }
}