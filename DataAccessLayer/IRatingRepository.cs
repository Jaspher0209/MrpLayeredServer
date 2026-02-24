using Models;

namespace DataAccessLayer;

public interface IRatingRepository
{
    bool AddRating(Rating rating, int mediaID);
    bool LikeRating(int id);
    bool DeleteRating(int id);
    bool UpdateRating(int id, Rating rating);
}