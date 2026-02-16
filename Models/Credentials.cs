namespace Models;

public class Credentials
{
    public string username { get; set; } = String.Empty;
    public string password { get; set; } = String.Empty;
    
    public Credentials()
    {
    }

    public Credentials(string usernameRequestBody, string passwordRequestBody)
    {
        username = usernameRequestBody;
        password = passwordRequestBody;
    }
}