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
        if(!_mediaRepository.Create(media))
            throw new MediaException("Failed to create media!");
    }
    
    // READ media - INCOMPLETE
    public Media GetSingleMedia(int id)
    {
        return _mediaRepository.GetMediaById(id) ?? throw new MediaException("Media not found!");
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