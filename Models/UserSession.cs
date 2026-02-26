namespace Models;

public class UserSession
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string Token { get; set; }
    
    public UserSession(int userId, string username, string token)
    {
        UserId = userId;
        Username = username;
        Token = token;
    }
}