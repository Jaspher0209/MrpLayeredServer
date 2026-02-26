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
        IMediaSearcher mediaSearcher, IMediaFilter mediaFilter)
    {
        _mediaRepository = mediaRepository;
        _averageMediaRatingCalculator = averageMediaRatingCalculator;
        _mediaSearcher = mediaSearcher;
        _mediaFilter = mediaFilter;
    }

    // CREATE media
    public void NewMedia(Media media, int userId)
    {
        if (!_mediaRepository.Create(media, userId))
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
        return _mediaRepository.GetAllMedias() ?? throw new MediaException("Media list is empty!");
    }

    // EDIT media
    public void EditMedia(Media media, int id, int userSessionId)
    {
        // Verify authenticity of logged-in user --> based on owner of media entry
        if (_mediaRepository.GetMediaByOwnerUserId(userSessionId) != userSessionId)
            throw new AuthentificationException("Not authorized to edit media!");

        if (!_mediaRepository.Update(media, id))
        {
            throw new MediaException("Media edit failed or could not find media by id!");
        }
    }

    // DELETE media
    public void DeleteMedia(int id, int userSessionId)
    {
        // Verify authenticity of logged-in user --> based on owner of media entry
        if (_mediaRepository.GetMediaByOwnerUserId(userSessionId) != userSessionId)
            throw new AuthentificationException("Not authorized to delete media!");

        if (!_mediaRepository.Delete(id))
            throw new MediaException("Media failed to delete or  could not find media!");
    }

    // Update average Media Rating - each time a new rating is added to corresponded media id (for editing rating does not work)
    public void UpdateAverageMediaRating(int mediaId)
    {
        try
        {
            float averageRating = _averageMediaRatingCalculator.CalculateAverageMediaRating(mediaId);
            _mediaRepository.UpdateAverageRating(mediaId, averageRating);
        }
        catch (RatingException ex)
        {
            Console.WriteLine("Media ID to update average rating not found!:  " + ex.Message);
        }
    }

    // Get media by title
    public List<Media> GetMediasByTitle(string title)
    {
        var foundMediaListByName = _mediaSearcher.SearchMediaByTitle(title);

        if (foundMediaListByName == null)
            throw new SearchMediaException("Media not found!");

        return foundMediaListByName;
    }

    public List<Media>? FilterMediaBy(string? genre, string? mediaType, int? releaseYear, int? ageRestriction,
        int? rating, string? sortBy)
    {
        var foundFilteredMediaList =
            _mediaFilter.FilterMediaBy(genre, mediaType, releaseYear, ageRestriction, rating, sortBy);

        if (foundFilteredMediaList == null)
            throw new FilterMediaException("Media not found!");

        return foundFilteredMediaList;
    }
}