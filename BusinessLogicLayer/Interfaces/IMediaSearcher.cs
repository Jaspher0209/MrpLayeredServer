using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IMediaSearcher
{
    List<Media>? SearchMediaByTitle(string title); 
}