using System.Data;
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
    
    public bool AddRating(Rating rating, int mediaID)
    {
        //Übergebe hier media id
        using var conn = _dbConnection.Connect();
        string sql = @"INSERT INTO ratings(stars, comment, user_id, media_id) 
                        VALUES (@stars, @comment, @user_id, @media_id)";
        try
        {
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("stars", rating.stars);
            cmd.Parameters.AddWithValue("comment", rating.comment);
            cmd.Parameters.AddWithValue("user_id", 1);
            cmd.Parameters.AddWithValue("media_id", mediaID);

            cmd.ExecuteNonQuery();
        }
        // throws exception if something wrong happened or media_id doesn't exist --> would be send in path anyways
        // "user_id is saved in system anyways"
        catch (NpgsqlException ex)
        {
            return false;
        }
        
        return true;
    }
}