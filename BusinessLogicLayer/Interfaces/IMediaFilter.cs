using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IMediaFilter
{
    List<Media>? FilterMediaBy(string? genre, string? mediaType, int? releaseYear, int? ageRestriction, int? rating,
        string? sortBy);
}