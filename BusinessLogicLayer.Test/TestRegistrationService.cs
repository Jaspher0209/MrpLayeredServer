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
    IUserRepository mockedRepo = Substitute.For<IUserRepository>();
    IValidateData mockedValidator = Substitute.For<IValidateData>();
    
    // no mocks
    RegistrationService register;
    private Credentials creds;
    
    [SetUp]
    public void Setup()
    {
        register = new RegistrationService(mockedValidator, mockedRepo);
        creds = new Credentials { username = "user", password = "password" };
    }
    
    [Test]
    public void TestRegistration_WhenUsernameAlreadyExists_ThrowsValidationException()
    {
        // Act - user as an existing username to "fail"
        mockedRepo.GetByUsername("user").Returns(new Credentials());
        
        try
        {
            register.Registration(creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected ValidationException was not thrown.");
        }
        catch (ValidationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }

        mockedRepo.Received(0).InsertUser("Tommy", "password");
    }
    
    [Test]
    public void TestRegistration_WhenInsertFailsAndReturnFalse_ThrowsRegistrationException()
    {
        // Act - make sure to return false - to throw exception
        mockedRepo.Received(0).InsertUser("Tommy", "password");
        mockedRepo.InsertUser("user", "password").Returns(false);
        
        try
        {
            register.Registration(creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected RegistrationException was not thrown.");
        }
        catch (RegistrationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
    }
}