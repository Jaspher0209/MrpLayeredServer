using Models;

namespace DataAccessLayer;

public class UserRepository : IUserRepository
{
    // Placeholder for fetching Data from Database
    private List<Credentials> _dummyRepo =
    [
        new Credentials("Jaspher", "password"),
        new Credentials("Tom", "password"),
        new Credentials("Harald", "password"),
        new Credentials("Muhammad", "password")
    ];

    public bool InsertUser(string username, string password)
    {
        //here comes the logic for inserting a new user
        Console.WriteLine($"User: {username} and Password: {password} inserted...");
        if (false)
        {
            return false;
        }

        return true;
    }

    public bool GetUserByUserNameAndPassword(string username, string password)
    {
        return _dummyRepo.Any(user => user.username == username && user.password == password);
    }
}