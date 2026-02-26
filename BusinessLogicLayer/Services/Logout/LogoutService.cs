using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;

namespace BusinessLogicLayer.Services.Logout;

public class LogoutService : ILogoutService
{
    private readonly IUserRepository _userRepository;

    public LogoutService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
    public void Logout(int userId)
    {
        var result = _userRepository.DeleteToken(userId);

        if (!result)
            throw new LogoutException("Logout failed.");
    }
}