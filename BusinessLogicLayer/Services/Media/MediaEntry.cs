using System;
using System.Collections.Generic;

namespace BusinessLogicLayer;

public class MediaEntry : IMediaEntry
{
    private string _title;
    private string _description;
    private string _mediaType;
    private int _releaseYear;
    private List<string> genres = new List<string>([]);
    private int _ageRestriction;

    MediaEntry(List<string> genres, string title, string description, int releaseYear, string mediaType, int  ageRestriction)
    {
        _title = title;
        _description = description;
        _mediaType = mediaType;
        _releaseYear = releaseYear;
        _ageRestriction = ageRestriction;
    }

    //incomplete
    public bool entryMedia()
    {
        Console.WriteLine($"Media Entry successfull");
        return true;
    }
}