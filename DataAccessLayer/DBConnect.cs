using Npgsql;

namespace DataAccessLayer;

public class DbConnect : IDBConnect
{
    private string _connectionString;

    public DbConnect(string connString)
    {
        _connectionString = connString;
    }
    
    // Connection to PostgreSQL - Database
    public NpgsqlConnection Connect()
    {
        var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        Console.WriteLine("Connected to PostgreSQL!");
        
        return conn;
    }
}