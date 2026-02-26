namespace BusinessLogicLayer.Exceptions;

public class ProfileViewException : Exception
{
    public ProfileViewException ()
    {}

    public ProfileViewException (string message) : base(message)
    {}

    public ProfileViewException (string message, Exception innerException) : base (message, innerException)
    {}    
}