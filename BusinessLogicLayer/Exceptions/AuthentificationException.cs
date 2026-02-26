namespace BusinessLogicLayer.Exceptions;

public class AuthentificationException : Exception
{
    public AuthentificationException ()
    {}

    public AuthentificationException (string message) : base(message)
    {}

    public AuthentificationException (string message, Exception innerException) : base (message, innerException)
    {}    
}