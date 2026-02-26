using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.RatingServices;

public class CalculateAverageRatingMedia : ICalculateAverageMediaRating
{
    private readonly IMediaRepository _mediaRepository;
    private readonly IRatingRepository _ratingRepository;

    public CalculateAverageRatingMedia(IMediaRepository mediaRepository, IRatingRepository ratingRepository)
    {
        _mediaRepository = mediaRepository;
        _ratingRepository = ratingRepository;
    }

    // First receive a List of rating entries
    /*
    public List<Rating>? GetRatingsFromMediaById(int mediaId)
    {
        return _ratingRepository.GetRatingsByMediaId(mediaId);
    }
    */

    // Average media rating calculation - business logic
    public float CalculateAverageMediaRating(int mediaId)
    {
        try
        {
            var mediaRatingList = _ratingRepository.GetRatingsByMediaId(mediaId);
            float ratingSum = 0;

            if (mediaRatingList.Count > 0)
            {
                foreach (var rating in mediaRatingList)
                {
                    ratingSum += rating.stars;
                }

                int numbersOfRatingsOfSingleMedia = mediaRatingList.Count;

                return ratingSum / numbersOfRatingsOfSingleMedia;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return 0;
    }
}