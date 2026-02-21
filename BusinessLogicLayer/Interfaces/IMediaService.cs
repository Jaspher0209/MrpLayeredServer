using Models;

namespace BusinessLogicLayer.Interfaces;

public interface IMediaService
{
    void NewMedia(Media media);
    bool EditMedia(Media media);
    bool DeleteMedia(Media media);
    Media GetSingleMedia(int id);

}