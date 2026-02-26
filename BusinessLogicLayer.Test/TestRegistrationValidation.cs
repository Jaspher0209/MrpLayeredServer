using BusinessLogicLayer.Services.Registration;

namespace BusinessLogicLayer.Test;

[TestFixture]
public class TestsRegistrationValidation       // Test the validator
{
    [Test]
    public void TestUsernameIsNotOkay_whenEmptyString_returnsTrue()
    {
        // Arrange
        var validator = new RegistrationValidator();
        
        // Act
        var result = validator.UsernameIsNotOkay(string.Empty);
        
        // Assert
        Assert.That(result, Is.True);
    }
    
    [Test]
    public void TestUsernameIsNotOkay_whenNull_returnsTrue()
    {
        var validator = new RegistrationValidator();

        var result = validator.UsernameIsNotOkay(null);

        Assert.That(result, Is.True);
    }
    
    [Test]
    public void TestPasswortIsNotOkay_whenEmptyString_returnsTrue()
    {
        // Arrange
        var validator = new RegistrationValidator();
        
        // Act
        var validate = validator.PasswordIsNotOkay(string.Empty);
        
        // Assert
        Assert.That(validate, Is.True);
    }
    
    [Test]
    public void TestPasswordIsNotOkay_whenNull_returnsTrue()
    {
        var validator = new RegistrationValidator();

        var result = validator.PasswordIsNotOkay(null);

        Assert.That(result, Is.True);
    }
}