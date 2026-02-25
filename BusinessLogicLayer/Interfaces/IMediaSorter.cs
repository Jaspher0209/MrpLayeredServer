using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IMediaSorter
{
    List<Media> Sort(string? sortBy);
}