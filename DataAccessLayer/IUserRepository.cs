using Models;

namespace DataAccessLayer;

//IN PROGRESS - gar noch nicht begonnen
public interface IUserRepository
{
    List<Credentials> GetAll();
    Credentials? GetByUsername(string username);
    bool InsertUser(string username, string password);
    bool GetUserByUserNameAndPassword(string username, string password);
}