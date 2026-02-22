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
    
    // READ single media 
    public Media GetSingleMedia(int id)
    {
        return _mediaRepository.GetMediaById(id) ?? throw new MediaException("Media not found!");
    }

    // READ entire list of media 
    public List<Media>? GetAllMedias()
    {
        return _mediaRepository.GetAllMedias();
    }

    // EDIT media
    public bool EditMedia(Media media, int id)
    {
        return _mediaRepository.Update(media, id);
    }

    // DELETE media
    public bool DeleteMedia(int id)
    {
        if (_mediaRepository.Delete(id) is false)
            throw new MediaException("Media was not found!");
        
        return true;
    }
}