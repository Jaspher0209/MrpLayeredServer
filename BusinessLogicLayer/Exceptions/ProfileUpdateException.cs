namespace BusinessLogicLayer.Exceptions;

public class ProfileUpdateException : Exception
{
    public ProfileUpdateException ()
    {}

    public ProfileUpdateException (string message) : base(message)
    {}

    public ProfileUpdateException (string message, Exception innerException) : base (message, innerException)
    {}    
}