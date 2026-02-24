using Models;
using Npgsql;

namespace DataAccessLayer;

public class ProfileRepository : IProfileRepository
{
    private readonly IDBConnect _dbConnect;
    public ProfileRepository(IDBConnect dbConnect)
    {
        _dbConnect = dbConnect;
    }
    
    //Get the user profile by the id
    public UserProfile? GetUserProfile(int id)
    {
        using var conn = _dbConnect.Connect();
        var sql = "SELECT * FROM users WHERE id  = @id";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            // After registration - only Username and Passwort are set
            // email will be null first, before user edited it
            // inorder to get null, we must ask if email either is as an existing entry or null
            // for formating purposes(?)
            int emailOrdinal = reader.GetOrdinal("email");
            string? email = reader.IsDBNull(emailOrdinal) ? null : reader.GetString(emailOrdinal);
            
            int  favoriteGenreOrdinal = reader.GetOrdinal("favorite_genre");
            string? favoriteGenre = 
                reader.IsDBNull(favoriteGenreOrdinal) ? null : reader.GetString(favoriteGenreOrdinal);
            
            return new UserProfile
            (
                reader.GetString(reader.GetOrdinal("username")),
                email,
                favoriteGenre,
                reader.GetInt16(reader.GetOrdinal("given_ratings")),
                reader.GetFloat(reader.GetOrdinal("average_rating"))
            );
        }
        return null;
    }

    // Edit User profile
    public bool UpdateProfile(UserProfile profile, int id)
    {
        using var conn = _dbConnect.Connect();
        var sql = @"UPDATE users 
                        SET email = @email, favorite_genre = @favorite_genre 
                        WHERE id = @id";
        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("favorite_genre", profile.favoriteGenre ?? null!);
        cmd.Parameters.AddWithValue("email", profile.email ?? null!);

        return cmd.ExecuteNonQuery() > 0;
    }

    public UserProfile GetRatingHistory(int id)
    {
        throw new NotImplementedException();
    }
}