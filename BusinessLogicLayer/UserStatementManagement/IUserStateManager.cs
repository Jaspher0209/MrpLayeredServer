using Models;

namespace BusinessLogicLayer.UserStatementManagement;

public interface IUserStateManager
{
    UserSession? VerifyUserByTokenAndUserName(string token);
}