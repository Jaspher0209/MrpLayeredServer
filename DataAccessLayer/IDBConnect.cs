using Npgsql;

namespace DataAccessLayer;

public interface IDBConnect
{
    NpgsqlConnection Connect();
}