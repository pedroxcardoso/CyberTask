using CyberTask.API.Data;
using CyberTask.API.Models;
using CyberTask.API.Services;
using CyberTask.Tests.Helpers;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace CyberTask.Tests.Services;

public class AuthServiceTests
{
    private static AuthService CreateService(AppDbContext db)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test_secret_key_32_characters_ok!",
                ["Jwt:Issuer"] = "CyberTaskAPI",
                ["Jwt:Audience"] = "CyberTaskUI",
                ["Jwt:AccessTokenMinutes"] = "15",
                ["Jwt:RefreshTokenDays"] = "7"
            }).Build();
        return new AuthService(db, config);
    }

    [Fact]
    public async Task Register_CreatesUserWithHashedPassword()
    {
        var db = DbContextFactory.Create();
        var svc = CreateService(db);

        var user = await svc.RegisterAsync("Pedro", "pedro@test.com", "secret123");

        user.Should().NotBeNull();
        user.Email.Should().Be("pedro@test.com");
        user.PasswordHash.Should().NotBe("secret123");
        BCrypt.Net.BCrypt.Verify("secret123", user.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task Register_ThrowsOnDuplicateEmail()
    {
        var db = DbContextFactory.Create();
        var svc = CreateService(db);
        await svc.RegisterAsync("Pedro", "pedro@test.com", "secret123");

        var act = () => svc.RegisterAsync("Pedro2", "pedro@test.com", "other");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*email*");
    }

    [Fact]
    public async Task Login_ReturnsTokensForValidCredentials()
    {
        var db = DbContextFactory.Create();
        var svc = CreateService(db);
        await svc.RegisterAsync("Pedro", "pedro@test.com", "secret123");

        var result = await svc.LoginAsync("pedro@test.com", "secret123");

        result.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.User.Email.Should().Be("pedro@test.com");
    }

    [Fact]
    public async Task Login_ThrowsForWrongPassword()
    {
        var db = DbContextFactory.Create();
        var svc = CreateService(db);
        await svc.RegisterAsync("Pedro", "pedro@test.com", "secret123");

        var act = () => svc.LoginAsync("pedro@test.com", "wrong");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
