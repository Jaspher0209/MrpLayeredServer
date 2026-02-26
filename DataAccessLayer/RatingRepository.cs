using Models;
using Npgsql;

namespace DataAccessLayer;

public class RatingRepository : IRatingRepository
{
    private readonly IDBConnect _dbConnection;

    public RatingRepository(IDBConnect dbConnection)
    {
        _dbConnection = dbConnection;
    }

    // Get ratings by user id
    public List<Rating>? GetRatingByUserId(int userId)
    {
        using var conn = _dbConnection.Connect();
        string sql = "SELECT * FROM ratings WHERE user_id = @userId";

        try
        {
            var ratingList = new List<Rating>();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("userId", userId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var rating = new Rating(
                    reader.GetInt16(reader.GetOrdinal("stars")),
                    reader.GetString(reader.GetOrdinal("comment")),
                    reader.GetInt32(reader.GetOrdinal("likes"))
                );

                ratingList.Add(rating);
            }

            return ratingList.Count > 0 ? ratingList : null;
        }
        catch (NpgsqlException)
        {
            return null;
        }
    }

    // Get ratings by media id
    public List<Rating> GetRatingsByMediaId(int mediaId)
    {
        using var conn = _dbConnection.Connect();
        string sql = "SELECT * FROM ratings WHERE media_id = @mediaId";

        try
        {
            var ratingList = new List<Rating>();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("mediaId", mediaId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var rating = new Rating(
                    reader.GetInt16(reader.GetOrdinal("stars")),
                    reader.GetString(reader.GetOrdinal("comment")),
                    reader.GetInt32(reader.GetOrdinal("likes"))
                );

                ratingList.Add(rating);
            }

            return ratingList;
        }
        catch (NpgsqlException)
        {
            throw new Exception("Rating not found");
        }
    }

    // Insert rating on media_id with user_id
    public bool AddRating(Rating rating, int mediaId)
    {
        //Übergebe hier media id
        using var conn = _dbConnection.Connect();
        string sql = @"INSERT INTO ratings(stars, comment, user_id, media_id) 
                        VALUES (@stars, @comment, @user_id, @media_id)";
        try
        {
            // HIER MANUELL USERID EINGEBEN
            int dummyUserId = 3;
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("stars", rating.stars);
            cmd.Parameters.AddWithValue("comment", rating.comment);
            cmd.Parameters.AddWithValue("user_id", dummyUserId);
            cmd.Parameters.AddWithValue("media_id", mediaId);

            cmd.ExecuteNonQuery();
        }
        // throws exception if something wrong happened or media_id doesn't exist --> would be send in path anyway
        // "user_id is saved in system anyway"
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"Failed: {ex.Message}");
            return false;
        }

        return true;
    }

    // Like rating
    public bool LikeRating(int id)
    {
        using var conn = _dbConnection.Connect();
        string sql = @"UPDATE ratings
                        SET likes = likes + 1
                        WHERE id = @id";
        try
        {
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }

        return true;
    }

    // Delete rating
    public bool DeleteRating(int id)
    {
        using var conn = _dbConnection.Connect();
        string sql = "DELETE from ratings WHERE id  = @id";

        try
        {
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
        catch (NpgsqlException)
        {
            return false;
        }

        return true;
    }

    // Update rating
    public bool UpdateRating(int id, Rating rating)
    {
        using var conn = _dbConnection.Connect();
        string sql = @"UPDATE ratings SET
                            stars = @stars,
                            comment = @comment
                          WHERE id = @id";

        try
        {
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.Parameters.AddWithValue("stars", rating.stars);
            cmd.Parameters.AddWithValue("comment", rating.comment);

            var affectRows = cmd.ExecuteNonQuery();

            return affectRows > 0;
        }
        catch (NpgsqlException)
        {
            return false;
        }
    }
}