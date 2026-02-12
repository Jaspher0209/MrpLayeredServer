namespace BusinessLogicLayer;

public interface IValidateData
{
    //Validate incoming data for Login and Registration
    bool UsernameIsOkay(string username);
    bool PasswordIsOkay(string password);
}