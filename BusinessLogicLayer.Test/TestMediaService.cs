using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.MediaEntries;
using DataAccessLayer;
using Models;
using NSubstitute;

namespace BusinessLogicLayer.Test;

[TestFixture]
public class TestMediaService
{
    IRatingRepository _mockedRatingRepo;
    IMediaRepository _mockedMediaRepo;
    ICalculateAverageMediaRating _mockedCalculateAverageMediaRating;
    IMediaSearcher _mockedMediaSearcher;
    IMediaFilter _mockedMediaFilter;

    MediaService _mediaService;
    Media _media;

    [SetUp]
    public void Setup()
    {
        _mockedMediaRepo = Substitute.For<IMediaRepository>();
        _mockedRatingRepo = Substitute.For<IRatingRepository>();

        _mockedCalculateAverageMediaRating = Substitute.For<ICalculateAverageMediaRating>();
        _mockedMediaSearcher = Substitute.For<IMediaSearcher>();
        _mockedMediaFilter = Substitute.For<IMediaFilter>();
        _mediaService = new MediaService(
            _mockedMediaRepo,
            _mockedCalculateAverageMediaRating,
            _mockedMediaSearcher,
            _mockedMediaFilter
        );

        _media = new Media(
            "title",
            "description",
            "mediaType",
            2000,
            ["genre"],
            16
        );
    }

    [Test]
    public void TestNewMedia_WhenAddingNewMedia_ThrowsException()
    {
        _mockedMediaRepo.Create(_media, 1).Returns(false);

        // Assert
        try
        {
            _mediaService.NewMedia(_media, 1);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (MediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestGetSingleMedia_WhenReceivingNoMediaById_ThrowsException()
    {
        _mockedMediaRepo.GetMediaById(1).Returns((Media)null!);

        // Assert
        try
        {
            _mediaService.GetSingleMedia(1);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (MediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestGetAllMedias_WhenReceivingEmptyMediaList_ThrowsException()
    {
        _mockedMediaRepo.GetAllMedias().Returns((List<Media>)null!);

        // Assert
        try
        {
            _mediaService.GetAllMedias();

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (MediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestEditMedia_WhenEditingMediaFailed_ThrowsException()
    {
        int mediaId = 1;
        int userSessionId = 1;
        
        _mockedMediaRepo.GetMediaByOwnerUserId(userSessionId).Returns(userSessionId);
        _mockedMediaRepo.Update(_media, mediaId).Returns(false);

        // Assert
        try
        {
            _mediaService.EditMedia(_media, mediaId, userSessionId);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (MediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestDeleteMedia_WhenDeletingMediaFailed_ThrowsException()
    {
        int userSessionId = 1;
        
        _mockedMediaRepo.GetMediaByOwnerUserId(userSessionId).Returns(userSessionId);
        _mockedMediaRepo.Delete(1).Returns(false);
        
        // Assert
        try
        {
            _mediaService.DeleteMedia(1, 1);
            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (MediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }
    
    [Test]
    public void TestDeleteMedia_WhenDeletingMediaUnauthorized_ThrowsException()
    {
        int userSessionId = 1;
        int someElse = 2;
        
        _mockedMediaRepo.GetMediaByOwnerUserId(userSessionId).Returns(someElse);
        
        // Assert
        try
        {
            _mediaService.DeleteMedia(someElse, userSessionId);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (AuthentificationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        _mockedMediaRepo.Received(0).Delete(1);
    }

    [Test]
    public void TestSearchMedia_WhenSearchingMediaByTitleReturnsNull_ThrowsException()
    {
        _mockedMediaRepo.GetMediaByTitle("title").Returns((List<Media>)null!);

        // Assert
        try
        {
            _mediaService.GetMediasByTitle("title");

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (SearchMediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }

        _mockedMediaSearcher.Received(1).SearchMediaByTitle("title");
    }

    [Test]
    public void TestFilterMedia_WhenSearchingMediaByDescriptionReturnsNull_ThrowsException()
    {
        _mockedMediaFilter.FilterMediaBy(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<int>(),
            Arg.Any<int>(),
            Arg.Any<int>(),
            "title"
            ).Returns((List<Media>)null!);
        
        // Assert
        try
        {
            _mediaService.FilterMediaBy("title", "mediaType", 2000, 16, 5, "title");

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (FilterMediaException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        
        _mockedMediaFilter.Received(1).FilterMediaBy("title", "mediaType", 2000, 16, 5, "title");
    }

    /*
    [Test]
    public void TestFilterMedia_WhenSearchingMediaByRatingReturnsNull_ThrowsException()
    {
        _mockedCalculateAverageMediaRating.CalculateAverageMediaRating(1).Returns(null);
        
        _mockedCalculateAverageMediaRating.Received(1).GetRatingsFromMediaById(1);
        
    }
    */
}