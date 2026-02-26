using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services.Profile;
using DataAccessLayer;
using Models;
using NSubstitute;

namespace BusinessLogicLayer.Test;

[TestFixture]
public class TestProfileService
{
    IProfileRepository _mockedProfileRepo;
    IRatingRepository _mockedRatingRepo;
    
    ProfileService _profileService;
    
    [SetUp]
    public void Setup()
    {
        _mockedProfileRepo = Substitute.For<IProfileRepository>();
        _mockedRatingRepo = Substitute.For<IRatingRepository>();
        
        _profileService = new ProfileService(_mockedProfileRepo, _mockedRatingRepo);
    }

    [Test]
    public void TestViewProfile_WhenProfileIdDoesNotExist_ThrowException()
    {
        int id = 99;
        _mockedProfileRepo.GetUserProfile(id).Returns((UserProfile?)null);

        try
        {
            _profileService.ViewProfile(id);
            Assert.Fail("Expected exception");
        }
        catch (UserNotFoundException)
        {
            Assert.That(true);
        }
    }
    
    [Test]
    public void TestEditProfile_WhenProfileIdDoesNotExist_ThrowException()
    {
        int id = 99;
        var userProfile = Arg.Any<UserProfile>();
        _mockedProfileRepo.UpdateProfile(userProfile, id).Returns(false);

        try
        {
            _profileService.EditProfile(userProfile, id);
            Assert.Fail("Expected exception");
        }
        catch (UserNotFoundException)
        {
            Assert.That(true);
        }
    }
    
    [Test]
    public void TestViewRatingHistory_WhenRatingHistoryDoesNotExist_ThrowException()
    {
        int id = 99;
        
        _mockedRatingRepo.GetRatingByUserId(id).Returns((List<Rating>?)null);

        try
        {
            _profileService.ViewRatingHistory(id);
            Assert.Fail("Expected exception");
        }
        catch (RatingException)
        {
            Assert.That(true);
        }
    }
}