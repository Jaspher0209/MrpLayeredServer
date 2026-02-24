namespace Models;

public class Rating
{
    public int stars { get; set; }
    public string comment { get; set; }
    public int likes { get; set; }

    public Rating(int stars, string comment,  int likes)
    {
        this.stars = stars;
        this.comment = comment;
        this.likes = likes;
    }
}