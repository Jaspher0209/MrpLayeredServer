using BusinessLogicLayer;
using BusinessLogicLayer.Interfaces;

namespace BusinessLogicLayer.Services.Login;

public class TokenGenerator : ITokenGenerator
{
    public string? GenerateToken()
    {
        return Guid.NewGuid().ToString();
    }
}