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
    public List<Rating>? GetRatingsFromMediaById(int mediaId)
    {
        return _ratingRepository.GetRatingsByMediaId(mediaId);
    }

    // Average media rating calculation - business logic
    public float CalculateAverageMediaRating(int mediaId)
    {
        var mediaRatingList = _ratingRepository.GetRatingsByMediaId(mediaId);

        float ratingSum = 0;

        if (mediaRatingList == null)
            throw new RatingException("Media rating list is empty or does not exist");
        
        foreach (var rating in mediaRatingList)
        {
            ratingSum += rating.stars;
        }

        int mediaRatingCount = mediaRatingList.Count;

        return ratingSum / mediaRatingCount;
    }
}