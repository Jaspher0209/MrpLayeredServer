using BusinessLogicLayer.Interfaces;
using DataAccessLayer;
using Models;

namespace BusinessLogicLayer.Services.MediaEntries;

public class MediaFilter : IMediaFilter
{
    private readonly IMediaRepository _mediaRepository;

    public MediaFilter(IMediaRepository repository)
    {
        _mediaRepository = repository;
    }
    
    public List<Media>? FilterMediaBy(string? genre, string? mediaType, int? releaseYear, int? ageRestriction, int? rating, string? sortBy)
    {
        return _mediaRepository.FilterMedia(genre, mediaType, releaseYear, ageRestriction, rating, sortBy) ?? null;
    }
}