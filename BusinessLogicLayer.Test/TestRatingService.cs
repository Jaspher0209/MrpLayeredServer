using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.RatingServices;
using DataAccessLayer;
using Models;
using NSubstitute;

namespace BusinessLogicLayer.Test;

[TestFixture]
public class TestRatingService
{
    IRatingRepository _mockedRatingRepo;
    IMediaRepository _mockedMediaRepo;
    IMediaService _mockedMediaService;
    ICalculateAverageMediaRating _mockedCalculateAverageMediaRating;
    RatingService _ratingService;

    Rating _rating;

    [SetUp]
    public void SetUp()
    {
        _mockedCalculateAverageMediaRating = Substitute.For<ICalculateAverageMediaRating>();
        _mockedMediaService = Substitute.For<IMediaService>();
        _mockedRatingRepo = Substitute.For<IRatingRepository>();
        _mockedMediaRepo = Substitute.For<IMediaRepository>();
        _ratingService = new RatingService(_mockedRatingRepo, _mockedMediaService);

        _rating = new Rating(5, "Comment", 0);
    }

    [Test]
    public void TestAddRating_WhenAddingNoExistingMediaId_ThrowsException()
    {
        _mockedRatingRepo.AddRating(_rating, 1).Returns(false);
        // Assert
        try
        {
            _ratingService.CreateRating(_rating, 1);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (RatingException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }

        _mockedMediaService.Received(0).UpdateAverageMediaRating(1);
    }

    [Test]
    public void TestLikeRating_WhenGivingLikesToRatings_ThrowsException()
    {
        _mockedRatingRepo.LikeRating(1).Returns(false);

        // Assert
        try
        {
            _ratingService.CreateRating(_rating, 1);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (RatingException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestDeleteRating_WhenDeleteNoExistingRating_ThrowsException()
    {
        _mockedRatingRepo.DeleteRating(1).Returns(false);

        // Assert
        try
        {
            _ratingService.CreateRating(_rating, 1);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (RatingException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestEditRating_WhenEditNoExistingRating_ThrowsException()
    {
        _mockedRatingRepo.UpdateRating(1, _rating).Returns(false);

        // Assert
        try
        {
            _ratingService.CreateRating(_rating, 1);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected MediaException was not thrown.");
        }
        catch (RatingException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }

    [Test]
    public void TestCalculateAverageMediaRating_WhenNoRatingsExist_Return0()
    {
        // Arrange
        var service = new CalculateAverageRatingMedia(_mockedMediaRepo, _mockedRatingRepo);
        _mockedRatingRepo.GetRatingsByMediaId(1).Returns(new List<Rating>());

        // Act - Should Return 0 if no other methods within got invoked
        var result = service.CalculateAverageMediaRating(1);

        // Assert
        Assert.That(result, Is.EqualTo(0f));
    }

    [Test]
    public void TestCalculateAverageMediaRating_WhenRatingsExist_ReturnsCorrectAverage()
    {
        // Arrange
        var ratingsList = new List<Rating>
        {
            new Rating(5, "comment", 0),
            new Rating(3, "comment", 0),
            new Rating(4, "comment", 0)
        };

        _mockedRatingRepo.GetRatingsByMediaId(1).Returns(ratingsList);

        var service = new CalculateAverageRatingMedia(_mockedMediaRepo, _mockedRatingRepo);

        // Act
        var result = service.CalculateAverageMediaRating(1);

        // Assert
        Assert.That(result, Is.EqualTo(4f));
    }
}