using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.RatingServices;

public class RatingService : IRatingService
{
    private readonly IRatingRepository _ratingRepository;
    private readonly IMediaService _mediaService;

    public RatingService(IRatingRepository ratingRepository,  IMediaService mediaService)
    {
        _ratingRepository = ratingRepository;
        _mediaService = mediaService;
    }
    
    // Create Rating + update average media rating
    public bool CreateRating(Rating rating,  int mediaId)
    {
        bool ratingAdded = _ratingRepository.AddRating(rating, mediaId);
        
        if (!ratingAdded)
            throw new RatingException("Rating already exist or Media does not exit!");
        
        _mediaService.UpdateAverageMediaRating(mediaId);        
        return true;
    }

    // Like rating
    public bool LikeRating(int ratingId)
    {
        bool ratingLiked = _ratingRepository.LikeRating(ratingId);
        if (!ratingLiked)
            throw new RatingException("Rating like already given or rating does not exist");
        
        return true;
    }

    // Delete rating
    public bool DeleteRating(int ratingId)
    {
        bool ratingDeleted = _ratingRepository.DeleteRating(ratingId);

        if (!ratingDeleted)
            throw new RatingException("Rating already deleted or rating does not exist");
        return true;
    }

    // Edit rating
    public bool EditRating(int ratingId, Rating rating)
    {
        bool ratingEdited = _ratingRepository.UpdateRating(ratingId, rating);
        //_mediaService.UpdateAverageMediaRating(mediaId);      

        if (!ratingEdited)
            throw new RatingException("Rating does not exit");
        return true;
    }
}