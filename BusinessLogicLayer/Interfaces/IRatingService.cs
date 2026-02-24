using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IRatingService
{
    bool CreateRating(Rating rating, int mediaID);
    bool LikeRating(Rating rating);
}