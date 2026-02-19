namespace Models;

public class Media
{
    public string title { get; set; }
    public string description { get; set; }
    public string mediaType { get; set; }
    public int releaseYear { get; set; }
    public List<string> genres { get; set; }
    public int ageRestriction { get; set; }

    public Media(string title, string description, string mediaType, 
        int releaseYear, List<string> genres, int ageRestriction)
    {
        this.title = title;
        this.description = description;
        this.mediaType = mediaType;
        this.releaseYear = releaseYear;
        this.genres = genres;
        this.ageRestriction = ageRestriction;
    }
}