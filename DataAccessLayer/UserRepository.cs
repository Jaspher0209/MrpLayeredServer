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

    // Verify token
    public UserSession? GetToken(string token)
    {
        using var conn = _dbConn.Connect();
        var sql = "SELECT * FROM auth WHERE token = @token";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("token", token);
        using var reader = cmd.ExecuteReader();
        
        if (!reader.Read())
            return null;
        
        var userSession = new UserSession(
            reader.GetInt32(3),
            reader.GetString(1),
            reader.GetString(2)
        );
        
        return userSession;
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
    public int? GetUserByUserNameAndPassword(Credentials credentials)
    {
        //var nameDoesNotExist = GetAll().Any(
        //    user => user.username == credentials.username && user.password == credentials.password);
        //return nameDoesNotExist;

        using var conn = _dbConn.Connect();

        var sql = "SELECT id FROM users WHERE username = @username AND password_hash = @password";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("username", credentials.username);
        cmd.Parameters.AddWithValue("password", credentials.password);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return null;

        int idOrdinal = reader.GetOrdinal("id");
        int userId = reader.GetInt32(idOrdinal);

        return userId;
    }
    
    // After authentification save token
    public void InsertToken(string username, int userId, string token)
    {
        using var conn = _dbConn.Connect();

        var sql = "INSERT INTO auth (username, user_id, token) VALUES (@username, @userId, @token)";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("username", username);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("token", token);

        cmd.ExecuteNonQuery();
    }

    public bool DeleteToken(int id)
    {
        using var conn = _dbConn.Connect();
        var sql = "DELETE FROM auth WHERE user_id = @user_id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("user_id", id);

        var affectedRows = cmd.ExecuteNonQuery();

        return affectedRows > 0;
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