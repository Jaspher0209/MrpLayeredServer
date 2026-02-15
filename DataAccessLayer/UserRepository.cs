namespace DataAccessLayer;

public class UserRepository : IUserRepository
{
    public bool insertUser(string username, string password)
    {
        //here comes the logic for inserting a new user
        
        Console.WriteLine($"User {username} and Password {password} registered");
        if (false)
        {
            return false;
        }
        return true;
    }
}