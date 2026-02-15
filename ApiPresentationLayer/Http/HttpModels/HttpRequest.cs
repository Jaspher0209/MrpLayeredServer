namespace ApiPresentationLayer.Http.HttpModels;

internal class HttpRequest
{
    public HttpMethod Method { get; set; }
    public string Path { get; set; }
    public Dictionary<string, string> QueryParams { get; set; }
    public Dictionary<string, string> Headers { get; set; }
    public string? Body { get; set; }

    public HttpRequest()
    {
        Method = HttpMethod.Get;
        Path = string.Empty;
        QueryParams = [];
        Headers = [];
        Body = null;
    }
}