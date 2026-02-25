namespace BusinessLogicLayer.Exceptions;

public class SearchMediaException : Exception
{
    public SearchMediaException ()
    {}

    public SearchMediaException (string message) : base(message)
    {}

    public SearchMediaException (string message, Exception innerException) : base (message, innerException)
    {}    
}