using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IMediaService
{
    void NewMedia(Media media, int userSessionId);
    void EditMedia(Media media, int id,  int userSessionId);
    void DeleteMedia(int id, int userSessionId);
    Media GetSingleMedia(int id);
    List<Media>? GetAllMedias();
    void UpdateAverageMediaRating(int mediaId);
    List<Media> GetMediasByTitle(string title);
    List<Media>? FilterMediaBy(string? genre, string? mediaType, int? releaseYear, int? ageRestriction, int? rating, string? sortBy);
}