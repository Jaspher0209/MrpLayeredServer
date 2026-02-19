using Models;

namespace DataAccessLayer;

public interface IMediaRepository
{
    Media GetMediaById(int id);
    bool Create(Media media);
    bool Update(Media media);
    bool Delete(Media media);
    
}