using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.Profile;

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IRatingRepository _ratingRepository;

    public ProfileService(IProfileRepository profileRepository,  IRatingRepository ratingRepository)
    {
        _profileRepository = profileRepository;
        _ratingRepository = ratingRepository;
    }

    // View a Profile
    public UserProfile? ViewProfile(int id)
    {
        var userProfile = _profileRepository.GetUserProfile(id);
        if(userProfile == null)
            throw new UserNotFoundException("Profile Not Found");
        return userProfile;
    }

    // Edit profile
    public bool EditProfile(UserProfile userProfile, int id)
    {
        if(!_profileRepository.UpdateProfile(userProfile, id))
            throw new UserNotFoundException("Profile Not Found");
        
        return true;
    }

    public List<Rating>? ViewRatingHistory(int id)
    {
        var ratingHistory = _ratingRepository.GetRatingByUserId(id);
        if(ratingHistory == null)
            throw new RatingException("Ratings Not Found");
        return ratingHistory;
    }
}