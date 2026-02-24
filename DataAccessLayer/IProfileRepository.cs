using Models;

namespace DataAccessLayer;

public interface IProfileRepository
{
    UserProfile? GetUserProfile(int id);
    bool UpdateProfile(UserProfile profile, int id);
    UserProfile GetRatingHistory(int id);
}