using Models;
using Npgsql;

namespace DataAccessLayer;

public class UserRepository : IUserRepository
{
    // Placeholder for fetching Data from Database
    private readonly IDBConnect _dbConn;

    public UserRepository(IDBConnect dbConn)
    {
        _dbConn = dbConn;
    }
    
    // Fetch entire list of users
    public List<Credentials> GetAll()
    {
        using var conn = _dbConn.Connect();
        
        var sql = "SELECT * FROM users";
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        
        var result = new List<Credentials>();

        while (reader.Read())
        {
            var credentials = new Credentials
            {
                username = reader.GetString(1),
                password = reader.GetString(2),
            };

            result.Add(credentials);
        }
        return result;
    }

    public UserProfile GetById(int id)
    {
        throw new NotImplementedException();
    }

    // Fetch single user by username
    public Credentials? GetByUsername(string username)
    {
        //var nameDoesNotExist = GetAll().SingleOrDefault(c => c.username == credentials.username);
        //return nameDoesNotExist;
        
        using var conn = _dbConn.Connect();

        var sql = "SELECT username, password_hash FROM users WHERE username = @username";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("username", username);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return null;

        return new Credentials
        {
            username = reader.GetString(0),
            password = reader.GetString(1)
        };
    }
    
    // Login Database Logic - INCOMPLETE
    public bool GetUserByUserNameAndPassword(Credentials credentials)
    {
        //var nameDoesNotExist = GetAll().Any(
        //    user => user.username == credentials.username && user.password == credentials.password);
        //return nameDoesNotExist;
        
        using var conn = _dbConn.Connect();

        var sql = "SELECT 1 FROM users WHERE username = @username AND password_hash = @password";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("username", credentials.username);
        cmd.Parameters.AddWithValue("password", credentials.password);

        using var reader = cmd.ExecuteReader();

        // true if dataset exist
        return reader.Read(); 
    }

    // Add credentials in database table 'users' (Registration)
    public bool InsertUser(string username, string password)
    {
        try
        {
            using var conn = _dbConn.Connect();
            
            var sql = "INSERT INTO users (username, password_hash) VALUES (@username, @password)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("username", username);
            cmd.Parameters.AddWithValue("password", password);
            cmd.ExecuteNonQuery();
        }
        catch (NpgsqlException)
        {
            return false;
        }
        
        return true;
    }

    

    
}