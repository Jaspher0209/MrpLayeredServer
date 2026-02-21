using Models;

namespace DataAccessLayer;

public interface IMediaRepository
{
    bool Create(Media media);
    Media? GetMediaById(int id);
    bool Update(Media media);
    bool Delete(Media media);
    
}