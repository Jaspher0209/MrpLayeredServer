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
    IUserRepository mockedRepo;
    IValidateData mockedValidator;

    // no mocks
    RegistrationService registerService;
    private Credentials creds;

    [SetUp]
    public void Setup()
    {
        mockedRepo = Substitute.For<IUserRepository>();
        mockedValidator = Substitute.For<IValidateData>();

        registerService = new RegistrationService(mockedValidator, mockedRepo);
        creds = new Credentials { username = "user", password = "password" };
    }

    [Test]
    public void TestRegistration_WhenUsernameAlreadyExists_ThrowsValidationException()
    {
        // Act - receive an existing user to set 'not null' --> to throw validation
        mockedRepo.GetByUsername("user").Returns(new Credentials());

        try
        {
            registerService.Registration(creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected ValidationException was not thrown.");
        }
        catch (ValidationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }

        // should not receive or called if GetByUsername() fails from the beginning on
        mockedRepo.Received(0).InsertUser("user", "password");
    }

    [Test]
    public void TestRegistration_WhenInsertFailsAndReturnFalse_ThrowsRegistrationException()
    {
        
        // Act - make sure to return false - to throw exception
        mockedRepo.InsertUser("user", "password").Returns(false);

        try
        {
            registerService.Registration(creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected RegistrationException was not thrown.");
        }
        catch (RegistrationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        
        // InsertUser() should be called one time, if every validation went well
        mockedRepo.Received(1).InsertUser("user", "password");
    }
}