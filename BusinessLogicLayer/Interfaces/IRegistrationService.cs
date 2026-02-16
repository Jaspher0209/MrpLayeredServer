using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IRegistrationService
{
    void Registration(Credentials credentials);
}