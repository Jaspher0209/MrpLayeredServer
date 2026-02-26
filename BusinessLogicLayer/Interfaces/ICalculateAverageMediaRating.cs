using Models;

namespace BusinessLogicLayer.Interfaces;

public interface ICalculateAverageMediaRating
{
    //List<Rating>? GetRatingsFromMediaById (int mediaId);
    float CalculateAverageMediaRating(int mediaId);
}