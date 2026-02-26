using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Services.Login;
using DataAccessLayer;
using Models;
using NSubstitute;

namespace BusinessLogicLayer.Test;

[TestFixture]
public class TestLoginService
{
    // mocks 
    IUserRepository mockedRepo;
    IValidateData mockedValidator;
    ITokenGenerator mockedTokenGenerator;

    // no mocks
    LoginService loginService;
    private Credentials creds;

    // Arrange
    [SetUp]
    public void SetUp()
    {
        mockedRepo = Substitute.For<IUserRepository>();
        mockedValidator = Substitute.For<IValidateData>();
        mockedTokenGenerator = Substitute.For<ITokenGenerator>();

        loginService = new LoginService(mockedValidator, mockedRepo, mockedTokenGenerator);
        creds = new Credentials { username = "user", password = "password" };
    }

    // Act
    [Test]
    public void TestLogin_WhenUserCannotVerifyCredential_ThrowsException()
    {
        // Prepare statement, to verify if creds are not correct, login should fail and throw exception
        mockedRepo.GetUserByUserNameAndPassword(creds).Returns(false);

        // Assert
        try
        {
            loginService.Login(creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected ValidationException was not thrown.");
        }
        catch (LoginException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        
        // Should not invoke method and generate token --> received nothing
        mockedTokenGenerator.Received(0).GenerateToken();
    }
}