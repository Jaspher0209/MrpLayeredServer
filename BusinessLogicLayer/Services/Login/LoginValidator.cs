namespace BusinessLogicLayer;

public class LoginValidator : IValidateData
{
    public bool UsernameIsOkay(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return false;
        }
        return true;
    }

    public bool PasswordIsOkay(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return false;
        }
        return true;
    }
}
