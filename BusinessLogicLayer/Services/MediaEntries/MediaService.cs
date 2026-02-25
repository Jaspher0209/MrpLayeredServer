using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.MediaEntries;

public class MediaService : IMediaService
{
    private readonly IMediaRepository _mediaRepository;
    private readonly ICalculateAverageMediaRating _averageMediaRatingCalculator;
    private readonly IMediaSearcher _mediaSearcher;
    private readonly IMediaFilter _mediaFilter;

    public MediaService(IMediaRepository mediaRepository, ICalculateAverageMediaRating averageMediaRatingCalculator,
                                IMediaSearcher mediaSearcher,  IMediaFilter mediaFilter)
    {
        _mediaRepository = mediaRepository;
        _averageMediaRatingCalculator = averageMediaRatingCalculator;
        _mediaSearcher = mediaSearcher;
        _mediaFilter = mediaFilter;
    }

    // CREATE media
    public void NewMedia(Media media)
    {
        if (!_mediaRepository.Create(media))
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

    // Update average Media Rating - each time a new rating is added to corresponded media id (for editing rating does not work)
    public void UpdateAverageMediaRating(int mediaId)
    {
        float averageRating = _averageMediaRatingCalculator.CalculateAverageMediaRating(mediaId);
        _mediaRepository.UpdateAverageRating(mediaId, averageRating);
    }

    // Get media by title
    public List<Media>? GetMediasByTitle(string title)
    {
        return _mediaSearcher.SearchMediaByTitle(title);
    }

    public List<Media>? FilterMediaBy(string? genre, string? mediaType, int? releaseYear, int? ageRestriction, int? rating, string? sortBy)
    {
        
        return _mediaFilter.FilterMediaBy(genre, mediaType, releaseYear, ageRestriction, rating, sortBy);
    }
}