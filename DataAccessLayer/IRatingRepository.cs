using Models;

namespace DataAccessLayer;

public interface IRatingRepository
{
    bool AddRating(Rating rating, int mediaID);
}