using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.MediaEntries;

public class MediaSearcher : IMediaSearcher
{
    private readonly IMediaRepository _mediaRepository;

    public MediaSearcher(IMediaRepository mediaRepository)
    {
        _mediaRepository = mediaRepository;
    }
    
    // Simple search for media by title
    public List<Media>? SearchMediaByTitle(string title)
    {
        return _mediaRepository.GetMediaByTitle(title) ?? null;
    }
}