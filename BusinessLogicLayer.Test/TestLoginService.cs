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
    IUserRepository _mockedRepo;
    IValidateData _mockedValidator;
    ITokenGenerator _mockedTokenGenerator;

    // no mocks
    LoginService _loginService;
    private Credentials _creds;

    // Arrange
    [SetUp]
    public void SetUp()
    {
        _mockedRepo = Substitute.For<IUserRepository>();
        _mockedValidator = Substitute.For<IValidateData>();
        _mockedTokenGenerator = Substitute.For<ITokenGenerator>();

        _loginService = new LoginService(_mockedValidator, _mockedRepo, _mockedTokenGenerator);
        _creds = new Credentials { username = "user", password = "password" };
    }

    // Act
    [Test]
    public void TestLogin_WhenUserCannotVerifyCredential_ThrowsException()
    {
        int userId = 99;
        string token = "abcd-efgh-1234-5678";
        
        _mockedValidator.UsernameIsNotOkay(_creds.username).Returns(false);
        _mockedValidator.PasswordIsNotOkay(_creds.username).Returns(false);
        
        // Prepare statement, to verify if creds are not correct, login should fail and throw exception
        _mockedRepo.GetUserByUserNameAndPassword(_creds).Returns((int?)null);

        // Assert
        try
        {
            _loginService.Login(_creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected ValidationException was not thrown.");
        }
        catch (LoginException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        
        // Should not invoke method and generate token --> received nothing
        _mockedTokenGenerator.Received(0).GenerateToken();
        _mockedRepo.Received(0).InsertToken(_creds.username, userId, token);
    }
    
    // Act
    [Test]
    public void TestLogin_WhenValidationFailsCredential_ThrowsException()
    {
        int userId = 99;
        string token = "abcd-efgh-1234-5678";
        
        _mockedValidator.UsernameIsNotOkay(_creds.username).Returns(true);
        _mockedValidator.PasswordIsNotOkay(_creds.username).Returns(true);
        
        _mockedRepo.GetUserByUserNameAndPassword(_creds).Returns((int?)null);

        // Assert
        try
        {
            _loginService.Login(_creds);

            // if we land here --> no exception was not thrown
            Assert.Fail("Expected ValidationException was not thrown.");
        }
        catch (ValidationException)
        {
            // if exception is thrown --> test good
            Assert.That(true);
        }
        
        // Should not invoke method and generate token --> received nothing
        _mockedRepo.Received(0).GetUserByUserNameAndPassword(_creds);
        _mockedTokenGenerator.Received(0).GenerateToken();
        _mockedRepo.Received(0).InsertToken(_creds.username, userId, token);
    }
}