using Models;

namespace DataAccessLayer;

//IN PROGRESS - gar noch nicht begonnen
public interface IUserRepository
{
    List<Credentials> GetAll();
    UserSession? GetToken(string token);
    Credentials? GetByUsername(string username);
    void InsertToken(string username, int userId, string token);
    bool DeleteToken(int userId);
    bool InsertUser(string username, string password);
    int? GetUserByUserNameAndPassword(Credentials credentials);
}