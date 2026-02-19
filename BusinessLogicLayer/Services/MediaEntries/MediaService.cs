using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.MediaEntries;

public class MediaService : IMediaService
{
    private readonly IMediaRepository _mediaRepository;
    
    public MediaService(IMediaRepository mediaRepository)
    {
        _mediaRepository = mediaRepository;
    }

    // CREATE media
    public void NewMedia(Media media)
    {
        if(_mediaRepository.Create(media) is false)
            throw new MediaException("Failed to create media!");
    }
    
    // READ media - INCOMPLETE
    public Media? GetMedia(int id)
    {
        throw new NotImplementedException();
    }

    // EDIT media - INCOMPLETE
    public bool EditMedia(Media media)
    {
        throw new NotImplementedException();
    }

    // DELETE media - INCOMPLETE
    public bool DeleteMedia(Media media)
    {
        throw new NotImplementedException();
    }
}