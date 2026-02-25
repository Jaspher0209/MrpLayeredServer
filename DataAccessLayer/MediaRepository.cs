using Models;
using Npgsql;

namespace DataAccessLayer;

public class MediaRepository : IMediaRepository
{
    private readonly IDBConnect _dbConnection;

    public MediaRepository(IDBConnect dbConnection)
    {
        _dbConnection = dbConnection;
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

    // READ a list full of filtered media attributes
    public List<Media> FilterMedia(string? title, string? genre, string? sortBy)
    {
        using var conn = _dbConnection.Connect();

        var sql = "SELECT * FROM media WHERE 1=1";
        var cmd = new NpgsqlCommand();
        cmd.Connection = conn;

        if (!string.IsNullOrEmpty(title))
        {
            sql += " AND title ILIKE @title";
            cmd.Parameters.AddWithValue("title", $"%{title}%");
        }

        if (!string.IsNullOrEmpty(genre))
        {
            sql += " AND @genre = ANY(genres)";
            cmd.Parameters.AddWithValue("genre", genre);
        }

        if (!string.IsNullOrEmpty(sortBy))
        {
            if (sortBy == "score")
                sql += " ORDER BY average_rating DESC";
            else if (sortBy == "year")
                sql += " ORDER BY release_year DESC";
        }

        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();
        var list = new List<Media>();

        while (reader.Read())
        {
            // mapping hier
        }

        return list;
    }

    // READ entire list of media - statement
    public List<Media> GetAllMedias()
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
        catch (NpgsqlException)
        {
            return false;
        }

        return true;
    }

    // Search media by title
    public List<Media> GetMediaByTitle(string title)
    {
        using var conn = _dbConnection.Connect();

        var sql = "SELECT * FROM media WHERE 1=1";
        var cmd = new NpgsqlCommand();
        cmd.Connection = conn;

        if (!string.IsNullOrEmpty(title))
        {
            sql += " AND title ILIKE @title";
            cmd.Parameters.AddWithValue("title", $"%{title}%");
        }

        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();
        var list = new List<Media>();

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

    // Filter media + (optional with sorting by title, year or average rating)
    public List<Media> FilterMedia(string? genre, string? mediaType, int? releaseYear, int? ageRestriction, int? rating, string? sortBy)
    {
        using var conn = _dbConnection.Connect();

        var sql = "SELECT * FROM media WHERE 1=1";
        using var cmd = new NpgsqlCommand();
        cmd.Connection = conn;

        // Filter: Genre
        if (!string.IsNullOrEmpty(genre))
        {
            sql += " AND @genre = ANY(genres)";
            cmd.Parameters.AddWithValue("genre", genre);
        }

        // Filter: Media Type
        if (!string.IsNullOrEmpty(mediaType))
        {
            sql += " AND media_type = @mediaType";
            cmd.Parameters.AddWithValue("mediaType", mediaType);
        }

        // Filter: Release Year
        if (releaseYear.HasValue)
        {
            sql += " AND release_year = @releaseYear";
            cmd.Parameters.AddWithValue("releaseYear", releaseYear.Value);
        }

        // Filter: Age Restriction
        if (ageRestriction.HasValue)
        {
            sql += " AND age_restriction <= @ageRestriction";
            cmd.Parameters.AddWithValue("ageRestriction", ageRestriction.Value);
        }

        // Filter: Rating
        if (rating.HasValue)
        {
            sql += " AND average_rating >= @rating";
            cmd.Parameters.AddWithValue("rating", rating.Value);
        }

        // Sort
        if (!string.IsNullOrEmpty(sortBy))
        {
            switch (sortBy.ToLower())
            {
                case "title":
                    sql += " ORDER BY title ASC";
                    break;

                case "year":
                    sql += " ORDER BY release_year DESC";
                    break;

                case "score":
                    sql += " ORDER BY average_rating DESC";
                    break;
            }
        }

        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();
        var list = new List<Media>();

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
}