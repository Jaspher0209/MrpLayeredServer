using Npgsql;

namespace DataAccessLayer;

public class DBConnect : IDBConnect
{
    private string _connectionString;

    public DBConnect(string connString)
    {
        _connectionString = connString;
    }
    
    public NpgsqlConnection Connect()
    {
        var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        Console.WriteLine("Connected to PostgreSQL!");
        
        return conn;
    }
}