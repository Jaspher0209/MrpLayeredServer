using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IRatingService
{
    bool CreateRating(Rating rating, int mediaID);
    bool LikeRating(int ratingId);
    bool DeleteRating(int ratingId);
    bool EditRating(int ratingId, Rating rating);
}