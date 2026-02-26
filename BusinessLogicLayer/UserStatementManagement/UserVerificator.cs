using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.UserStatementManagement;

public class UserVerificator : IUserStateManager
{
    IUserRepository _userRepository;

    public UserVerificator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
    // Verify Authentification by checking data base
    public UserSession? VerifyUserByTokenAndUserName(string token)
    {
        var userSession = _userRepository.GetToken(token);

        return userSession;
    }
}