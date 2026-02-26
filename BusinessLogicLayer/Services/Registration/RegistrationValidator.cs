using BusinessLogicLayer.Interfaces;

namespace BusinessLogicLayer.Services.Registration;

public class RegistrationValidator : IValidateData
{
    public bool UsernameIsNotOkay(string? username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return true;
        }
        return false;
    }

    public bool PasswordIsNotOkay(string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return true;
        }
        return false;
    }
}