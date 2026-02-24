namespace Models;

public class UserProfile
{
    public string username { get; set; }
    public string? email { get; set; }
    public string? favoriteGenre { get; set; }
    public int? givenRatings { get; set; }
    public float? averageRating { get; set; }
    
    
    public UserProfile(string username, string? email, string? favoriteGenre, int? givenRatings, float? averageRating)
    {
        this.username = username;
        this.email = email;
        this.favoriteGenre = favoriteGenre;
        this.givenRatings = givenRatings;
        this.averageRating = averageRating;
    }
}