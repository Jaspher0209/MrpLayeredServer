using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.Registration;
using DataAccessLayer;
using Models;
using NSubstitute;

namespace BusinessLogicLayer.Test;

[TestFixture]
public class TestRegistrationService
{
    // mocks 
    IUserRepository _mockedRepo;
    IValidateData _mockedValidator;

    // no mocks
    RegistrationService _registerService;
    private Credentials _creds;

    [SetUp]
    public void Setup()
    {
        _mockedRepo = Substitute.For<IUserRepository>();
        _mockedValidator = Substitute.For<IValidateData>();

        _registerService = new RegistrationService(_mockedValidator, _mockedRepo);
        _creds = new Credentials { username = "user", password = "password" };
    }

    [Test]
    public void TestRegistration_WhenUsernameAlreadyExists_ThrowsValidationException()
    {
        // Act - receive an existing user to set 'not null' --> to throw validation
        _mockedRepo.GetByUsername("user").Returns(new Credentials());

        try
        {
            _registerService.Registration(_creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected ValidationException was not thrown.");
        }
        catch (ValidationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }

        // should not receive or called if GetByUsername() fails from the beginning on
        _mockedRepo.Received(0).InsertUser("user", "password");
    }

    [Test]
    public void TestRegistration_WhenInsertFailsAndReturnFalse_ThrowsRegistrationException()
    {
        _mockedValidator.UsernameIsNotOkay(_creds.username).Returns(false);
        _mockedValidator.PasswordIsNotOkay(_creds.username).Returns(false);
        
        // Act - make sure to return false - to throw exception
        _mockedRepo.InsertUser("user", "password").Returns(false);

        try
        {
            _registerService.Registration(_creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected RegistrationException was not thrown.");
        }
        catch (RegistrationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        
        // InsertUser() should be called one time, if every validation went well
        _mockedRepo.Received(1).InsertUser("user", "password");
    }
}