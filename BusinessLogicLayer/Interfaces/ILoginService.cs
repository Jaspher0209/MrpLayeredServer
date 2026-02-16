using Models;

namespace BusinessLogicLayer.Interfaces
{
    public interface ILoginService
    {
        string? Login(Credentials credentials);
    }
        
}

