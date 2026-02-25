using Models;

namespace DataAccessLayer;

public interface IRatingRepository
{
    List<Rating>? GetRatingByUserId(int userId);
    List<Rating>? GetRatingsByMediaId(int mediaId);
    bool AddRating(Rating rating, int mediaID);
    bool LikeRating(int id);
    bool DeleteRating(int id);
    bool UpdateRating(int id, Rating rating);
}