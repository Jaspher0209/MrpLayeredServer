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
    
    // CREATE media - statement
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
    
    // READ single media by id - statement
    public Media? GetMediaById(int id)
    {
        using var conn = _dbConnection.Connect();
        var sql = "SELECT * FROM media WHERE id = @id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Media(
                reader.GetString(reader.GetOrdinal("title")),
                reader.GetString(reader.GetOrdinal("description")),
                reader.GetString(reader.GetOrdinal("media_type")),
                reader.GetInt32(reader.GetOrdinal("release_year")),
                reader.GetFieldValue<string[]>(reader.GetOrdinal("genres")).ToList(),
                reader.GetInt32(reader.GetOrdinal("age_restriction"))
            );
        }
        return null;
    }

    // READ entire list of media - statement
    public List<Media>? GetAllMedias()
    {
        var list = new List<Media>();
        
        using var conn = _dbConnection.Connect();
        var sql = "SELECT * FROM media";
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        
        while (reader.Read())
        {
            var media = new Media(
                reader.GetString(reader.GetOrdinal("title")),
                reader.GetString(reader.GetOrdinal("description")),
                reader.GetString(reader.GetOrdinal("media_type")),
                reader.GetInt32(reader.GetOrdinal("release_year")),
                reader.GetFieldValue<string[]>(reader.GetOrdinal("genres")).ToList(),
                reader.GetInt32(reader.GetOrdinal("age_restriction"))
            );

            list.Add(media);
        }
        return list;
    }

    // UPDATE single media - statement
    public bool Update(Media media, int id)
    {
        using var conn = _dbConnection.Connect();

        var sql = @" UPDATE media SET 
                        title = @title,
                        description = @description,
                        media_type = @mediaType,
                        release_year = @releaseYear,
                        genres = @genres,
                        age_restriction = @ageRestriction
                      WHERE id = @id;";

        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("title", media.title);
        cmd.Parameters.AddWithValue("description", media.description);
        cmd.Parameters.AddWithValue("mediaType", media.mediaType);
        cmd.Parameters.AddWithValue("releaseYear", media.releaseYear);
        cmd.Parameters.AddWithValue("genres", media.genres.ToArray());
        cmd.Parameters.AddWithValue("ageRestriction", media.ageRestriction);
        cmd.Parameters.AddWithValue("id", id);

        var affectedRows = cmd.ExecuteNonQuery();

        return affectedRows > 0;
    }
    
    public bool Delete(int id)
    {
        using var conn = _dbConnection.Connect();

        var sql = "DELETE FROM media WHERE id = @id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);

        var affectedRows = cmd.ExecuteNonQuery();

        return affectedRows > 0;
    }

    // Update Average Rating of corresponded media id in DB
    public bool UpdateAverageRating(int mediaId, float averageRating)
    {
        using var conn = _dbConnection.Connect();

        var sql = @"UPDATE media
                      SET average_rating = @averageRating
                      WHERE id = @id";
        try
        {
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", mediaId);
            cmd.Parameters.AddWithValue("averageRating", averageRating);
            cmd.ExecuteNonQuery();

        }
        catch (NpgsqlException ex)
        {
            return false;
        }
        return true;
    }
}