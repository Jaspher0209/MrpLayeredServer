namespace BusinessLogicLayer.Interfaces;

public interface IValidateData
{
    //Validate incoming data for Login and Registration
    bool UsernameIsNotOkay(string username);
    bool PasswordIsNotOkay(string password);
}