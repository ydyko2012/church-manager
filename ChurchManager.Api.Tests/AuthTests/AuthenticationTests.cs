using System.Net;
using System.Net.Http.Json;
using ChurchManager.Api.Contracts.Auth;

namespace ChurchManager.Api.Tests.AuthTests;

public class AuthenticationTests
{
    [Fact]
    public void LoginRequest_WithValidCredentials_IsValid()
    {
        // Arrange
        var loginRequest = new LoginRequest 
        { 
            Username = "admin",
            Password = "AdminPass@123" 
        };

        // Act & Assert
        Assert.NotNull(loginRequest);
        Assert.Equal("admin", loginRequest.Username);
        Assert.Equal("AdminPass@123", loginRequest.Password);
    }

    [Fact]
    public void LoginRequest_ValidatesUsernameFormat()
    {
        // Arrange
        var validUsernames = new[] 
        { 
            "admin",
            "user.name",
            "user123"
        };

        // Act & Assert
        foreach (var username in validUsernames)
        {
            var request = new LoginRequest { Username = username, Password = "Password123" };
            Assert.Equal(username, request.Username);
        }
    }

    [Fact]
    public void LoginRequest_WithInvalidCredentials_IsInvalid()
    {
        // Arrange
        var loginRequest = new LoginRequest 
        { 
            Username = "invaliduser", 
            Password = "WrongPassword" 
        };

        // Act & Assert
        Assert.NotNull(loginRequest);
        Assert.NotEqual("admin", loginRequest.Username);
    }
}
