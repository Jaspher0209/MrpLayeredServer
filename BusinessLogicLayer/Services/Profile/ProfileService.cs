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
        return _profileRepository.GetUserProfile(id);
    }

    // Edit profile
    public bool EditProfile(UserProfile userProfile, int id)
    {
        if(!_profileRepository.UpdateProfile(userProfile, id))
            throw new ProfileUpdateException("Profile Not Found");
        
        return true;
    }

    public List<Rating>? ViewRatingHistory(int id)
    {
        return _ratingRepository.GetRatingByUserId(id);
    }
}