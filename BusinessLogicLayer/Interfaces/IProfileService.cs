using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IProfileService
{
    UserProfile? ViewProfile(int id);
    bool EditProfile(UserProfile userProfile, int id);
    List<Rating>? ViewRatingHistory(int id);
}