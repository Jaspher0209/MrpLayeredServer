namespace DataAccessLayer;

//IN PROGRESS - gar noch nicht begonnen
public interface IUserRepository
{
    bool InsertUser(string username, string password);
    bool GetUserByUserNameAndPassword(string username, string password);
}