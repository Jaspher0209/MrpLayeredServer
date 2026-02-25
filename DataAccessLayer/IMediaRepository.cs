using Models;

namespace DataAccessLayer;

public interface IMediaRepository
{
    bool Create(Media media);
    Media? GetMediaById(int id);
    List<Media>? GetAllMedias();
    bool Update(Media media, int id);
    bool Delete(int id);
    bool UpdateAverageRating(int mediaId, float averageRating);
}