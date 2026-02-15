namespace ApiPresentationLayer.Http;

public enum HttpMethod
{
    Get,
    Post,
    Put,
    Delete
}

public static class HttpMethodUtitities
{
    public static HttpMethod GetMethod(string method)
    {
        var parsedMethod = method.ToUpperInvariant() switch
        {
            "GET" => HttpMethod.Get,
            "POST" => HttpMethod.Post,
            "PUT" => HttpMethod.Put,
            "DELETE" => HttpMethod.Delete,
            _ => throw new InvalidDataException($"Unsupported HTTP method: {method}"),
        };

        return parsedMethod;
    }
}