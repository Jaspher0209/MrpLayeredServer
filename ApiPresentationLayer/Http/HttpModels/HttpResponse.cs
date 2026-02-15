namespace ApiPresentationLayer.Http.HttpModels;

internal class HttpResponse
{
    public HttpStatusCode StatusCode { get; set; }
    public string? Body { get; set; }
}