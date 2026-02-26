namespace BusinessLogicLayer.Exceptions;

public class FilterMediaException : Exception
{
    public FilterMediaException ()
    {}

    public FilterMediaException (string message) : base(message)
    {}

    public FilterMediaException (string message, Exception innerException) : base (message, innerException)
    {}    
}