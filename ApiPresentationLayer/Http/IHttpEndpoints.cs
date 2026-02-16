using ApiPresentationLayer.Http.HttpModels;

namespace ApiPresentationLayer.Http;

internal interface IHttpEndpoints
{
    //each time a certain inheritors of this interface is called, depending on the endpoint
    //single endpoint (class) implements those methods differently (not in this case)
    bool CanHandle(HttpRequest request);
    HttpResponse Handle(HttpRequest request);
}