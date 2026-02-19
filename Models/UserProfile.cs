namespace Models;

public class UserProfile
{
    public string Username { get; set; }
    public string Name{ get; set; }
    public string Surname{ get; set; }
    public string Email { get; set; }
    
    
    public UserProfile(string username, string name, string surname, string email)
    {
        Username = username;
        Name = name;
        Surname = surname;
        Email = email;
    }

}