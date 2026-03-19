using FluentAssertions;
using Mailchk.Exceptions;
using Mailchk.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Mailchk.Tests;

public class MailchkClientTests
{
    [Fact]
    public void Constructor_WithValidApiKey_ShouldCreateClient()
    {
        // Arrange & Act
        using var client = new MailchkClient("valid-api-key");

        // Assert
        client.Should().NotBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidApiKey_ShouldThrowArgumentException(string? invalidApiKey)
    {
        // Act & Assert
        var action = () => new MailchkClient(invalidApiKey!);
        action.Should().Throw<ArgumentException>()
            .WithParameterName("apiKey");
    }

    [Fact]
    public void Constructor_WithCustomBaseUrl_ShouldCreateClient()
    {
        // Arrange & Act
        using var client = new MailchkClient("test-key", "https://custom.api.com/v1");

        // Assert
        client.Should().NotBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user.example.com")]
    public async Task ValidateAsync_WithInvalidEmail_ShouldThrowArgumentException(string? invalidEmail)
    {
        // Arrange
        using var client = new MailchkClient("test-key");

        // Act & Assert
        await client.Invoking(c => c.ValidateAsync(invalidEmail!))
            .Should().ThrowAsync<ArgumentException>()
            .WithParameterName("email");
    }

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("test.email+tag@domain.co.uk")]
    [InlineData("user123@test-domain.org")]
    [InlineData("a@b.co")]
    public async Task ValidateAsync_WithValidEmailFormat_ShouldNotThrowFormatException(string validEmail)
    {
        // Arrange
        using var client = new MailchkClient("test-key");

        // Act & Assert - Should not throw ArgumentException for format
        // (Will throw for network/HTTP issues, but not format validation)
        var action = async () =>
        {
            try { await client.ValidateAsync(validEmail); }
            catch (ArgumentException) { throw; }
            catch { /* network errors expected */ }
        };
        await action.Should().NotThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ValidateBulkAsync_WithNullEmails_ShouldThrowArgumentNullException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");

        // Act & Assert
        await client.Invoking(c => c.ValidateBulkAsync(null!))
            .Should().ThrowAsync<ArgumentNullException>()
            .WithParameterName("emails");
    }

    [Fact]
    public async Task ValidateBulkAsync_WithEmptyEmails_ShouldThrowArgumentException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var emptyEmails = new List<string>();

        // Act & Assert
        await client.Invoking(c => c.ValidateBulkAsync(emptyEmails))
            .Should().ThrowAsync<ArgumentException>()
            .WithParameterName("emails");
    }

    [Fact]
    public async Task ValidateBulkAsync_WithTooManyEmails_ShouldThrowArgumentException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var tooManyEmails = Enumerable.Range(1, 101)
            .Select(i => $"user{i}@example.com")
            .ToList();

        // Act & Assert
        await client.Invoking(c => c.ValidateBulkAsync(tooManyEmails))
            .Should().ThrowAsync<ArgumentException>()
            .WithParameterName("emails")
            .WithMessage("*100*");
    }

    [Fact]
    public async Task ValidateBulkAsync_WithInvalidEmailInList_ShouldThrowArgumentException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var emails = new[] { "valid@example.com", "invalid-email", "another@valid.com" };

        // Act & Assert
        await client.Invoking(c => c.ValidateBulkAsync(emails))
            .Should().ThrowAsync<ArgumentException>()
            .WithParameterName("emails")
            .WithMessage("*index 1*");
    }

    [Fact]
    public async Task ValidateBulkAsync_WithNullEmailInList_ShouldThrowArgumentException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var emails = new[] { "valid@example.com", null!, "another@valid.com" };

        // Act & Assert
        await client.Invoking(c => c.ValidateBulkAsync(emails))
            .Should().ThrowAsync<ArgumentException>()
            .WithParameterName("emails")
            .WithMessage("*index 1*");
    }

    [Fact]
    public async Task ValidateBulkAsync_WithEmptyEmailInList_ShouldThrowArgumentException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var emails = new[] { "valid@example.com", "", "another@valid.com" };

        // Act & Assert
        await client.Invoking(c => c.ValidateBulkAsync(emails))
            .Should().ThrowAsync<ArgumentException>()
            .WithParameterName("emails")
            .WithMessage("*index 1*");
    }

    [Fact]
    public async Task ValidateBulkAsync_WithValidEmails_ShouldNotThrowValidationException()
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var emails = new[]
        {
            "user1@example.com",
            "user2@domain.org",
            "test+tag@company.co.uk"
        };

        // Act & Assert - Should not throw ArgumentException for format validation
        // (Will throw for network/HTTP issues, but not format validation)
        var action = async () =>
        {
            try { await client.ValidateBulkAsync(emails); }
            catch (ArgumentException) { throw; }
            catch { /* network errors expected */ }
        };
        await action.Should().NotThrowAsync<ArgumentException>();
    }

    [Fact]
    public void Dispose_ShouldNotThrow()
    {
        // Arrange
        var client = new MailchkClient("test-key");

        // Act & Assert
        var action = () => client.Dispose();
        action.Should().NotThrow();
    }

    [Fact]
    public void Dispose_MultipleCallsShouldNotThrow()
    {
        // Arrange
        var client = new MailchkClient("test-key");

        // Act & Assert
        client.Dispose();
        var action = () => client.Dispose();
        action.Should().NotThrow();
    }

    [Fact]
    public async Task DisposedClient_ShouldThrowObjectDisposedException()
    {
        // Arrange
        var client = new MailchkClient("test-key");
        client.Dispose();

        // Act & Assert
        await client.Invoking(c => c.ValidateAsync("test@example.com"))
            .Should().ThrowAsync<ObjectDisposedException>();

        await client.Invoking(c => c.ValidateBulkAsync(new[] { "test@example.com" }))
            .Should().ThrowAsync<ObjectDisposedException>();
    }

    [Theory]
    [InlineData("  test@example.com  ")]
    [InlineData("TEST@EXAMPLE.COM")]
    [InlineData("Test@Example.Com")]
    public async Task ValidateAsync_ShouldNormalizeEmail(string email)
    {
        // Arrange
        using var client = new MailchkClient("test-key");

        // Act & Assert - Should not throw for normalization
        var action = async () =>
        {
            try { await client.ValidateAsync(email); }
            catch (ArgumentException) { throw; }
            catch { /* network errors expected */ }
        };
        await action.Should().NotThrowAsync<ArgumentException>();
    }

    [Fact]
    public void ServiceCollection_AddMailchk_WithApiKey_ShouldRegisterServices()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMailchk("test-api-key");

        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetService<IMailchkClient>();
        
        client.Should().NotBeNull();
        client.Should().BeOfType<MailchkClientWithFactory>();
    }

    [Fact]
    public void ServiceCollection_AddMailchk_WithOptions_ShouldRegisterServices()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMailchk(options =>
        {
            options.ApiKey = "test-api-key";
            options.BaseUrl = "https://custom.api.com/v1";
            options.Timeout = TimeSpan.FromSeconds(45);
        });

        // Assert
        var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetService<IMailchkClient>();
        
        client.Should().NotBeNull();
    }

    [Fact]
    public void ServiceCollection_AddMailchk_WithNullAction_ShouldThrowArgumentNullException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        var action = () => services.AddMailchk((Action<MailchkOptions>)null!);
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ServiceCollection_AddMailchk_WithInvalidOptions_ShouldThrowOnBuild()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMailchk(options =>
        {
            options.ApiKey = ""; // Invalid
        });

        // Act & Assert - DI wraps validation errors in OptionsValidationException
        var action = () => services.BuildServiceProvider().GetRequiredService<IMailchkClient>();
        action.Should().Throw<Exception>().WithMessage("*API key*");
    }

    [Fact]
    public async Task UsingStatement_ShouldDisposeCorrectly()
    {
        // Arrange & Act & Assert
        var action = async () =>
        {
            using var client = new MailchkClient("test-key");
            // Client should be available here
            client.Should().NotBeNull();
            
            // This will throw network error, but shouldn't throw ObjectDisposedException
            try
            {
                await client.ValidateAsync("test@example.com");
            }
            catch (Exception ex)
            {
                ex.Should().NotBeOfType<ObjectDisposedException>();
            }
        };

        await action.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(100)]
    public async Task ValidateBulkAsync_WithValidCount_ShouldNotThrowCountException(int count)
    {
        // Arrange
        using var client = new MailchkClient("test-key");
        var emails = Enumerable.Range(1, count)
            .Select(i => $"user{i}@example.com")
            .ToList();

        // Act & Assert
        var action = async () =>
        {
            try { await client.ValidateBulkAsync(emails); }
            catch (ArgumentException) { throw; }
            catch { /* network errors expected */ }
        };
        await action.Should().NotThrowAsync<ArgumentException>();
    }
}