using Models;
using Npgsql;

namespace DataAccessLayer;

public class MediaRepository : IMediaRepository
{
    private readonly IDBConnect _dbConnection;

    public MediaRepository(IDBConnect dbConnection)
    {
        _dbConnection  = dbConnection;
    }
    
    public Media GetMediaById(int id)
    {
        throw new NotImplementedException();
    }

    public bool Create(Media media)
    {
        using var conn = _dbConnection.Connect();
        var sql = $"INSERT INTO media (title, description, media_type, release_year, genres, age_restriction) " +
                  $"VALUES (@title, @description, @media_type, @release_year, @genres, @age_restriction)";

        try
        {
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("title", media.title);
            cmd.Parameters.AddWithValue("description", media.description);
            cmd.Parameters.AddWithValue("media_type", media.mediaType);
            cmd.Parameters.AddWithValue("release_year", media.releaseYear);
            cmd.Parameters.AddWithValue("genres", media.genres.ToArray());
            cmd.Parameters.AddWithValue("age_restriction", media.ageRestriction);

            cmd.ExecuteNonQuery();
        }
        catch (NpgsqlException)
        {
            Console.WriteLine("Etwas ist passiert");
            return false;
        }
        
        return true;
    }

    public bool Update(Media media)
    {
        throw new NotImplementedException();
    }

    public bool Delete(Media media)
    {
        throw new NotImplementedException();
    }
}