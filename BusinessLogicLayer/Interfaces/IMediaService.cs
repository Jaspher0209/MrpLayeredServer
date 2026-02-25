using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IMediaService
{
    void NewMedia(Media media);
    bool EditMedia(Media media, int id);
    bool DeleteMedia(int id);
    Media GetSingleMedia(int id);
    List<Media>? GetAllMedias();
    void UpdateAverageMediaRating(int mediaId);
    List<Media>? GetMediasByTitle(string title);
    List<Media>? FilterMediaBy(string? genre, string? mediaType, int? releaseYear, int? ageRestriction, int? rating, string? sortBy);
}