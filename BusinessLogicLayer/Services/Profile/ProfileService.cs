using BusinessLogicLayer.Interfaces;
using DataAccessLayer;

namespace BusinessLogicLayer.Services.Profile;

public class ProfileService : IProfileService
{

    // 1. Authenticate through Token
    // 2. Get a repository
    // 3. Fetch data from DB
    // 4. View profile
    // 5. Edit profile

    private readonly IUserRepository _userRepository;

    public ProfileService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void ViewProfile(int id)
    {
        _userRepository.GetById(id);
    }
}