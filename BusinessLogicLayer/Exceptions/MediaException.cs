namespace BusinessLogicLayer.Exceptions;

public class MediaException : Exception
{
    public MediaException ()
    {}

    public MediaException (string message) : base(message)
    {}

    public MediaException (string message, Exception innerException) : base (message, innerException)
    {}    
}