using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.RatingServices;

public class RatingService : IRatingService
{
    private readonly IRatingRepository _ratingRepository;

    public RatingService(IRatingRepository ratingRepository)
    {
        _ratingRepository = ratingRepository;
    }
    
    public bool CreateRating(Rating rating,  int mediaId)
    {
        if (!_ratingRepository.AddRating(rating, mediaId))
            throw new RatingException("Rating already exist or Media does not exit!");
        return true;
    }

    public bool LikeRating(Rating rating)
    {
        throw new NotImplementedException();
    }
}