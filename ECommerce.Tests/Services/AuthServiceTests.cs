
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.User;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce.Tests.Services;

public class AuthServiceTests
{
    private static (ApplicationDbContext Context, AuthService Service)
        CreateService()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "ECommerce-Test-Key-2026-Only-For-Unit-Testing-123456!",
            ["Jwt:Issuer"] = "ECommerce.Api",
            ["Jwt:Audience"] = "ECommerce.Client",
            ["Jwt:ExpiryMinutes"] = "60"
        };

        IConfiguration configuration =
            new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

        var service = new AuthService(context, configuration);

        return (context, service);
    }

    [Fact]
    public async Task RegisterAsync_CreatesCustomerAndUser()
    {
        var (context, service) = CreateService();

        try
        {
            var result = await service.RegisterAsync(
                new RegisterRequestDto
                {
                    FullName = "Test Customer",
                    Email = "TEST@GMAIL.COM",
                    Password = "Customer@123"
                });

            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "test@gmail.com");

            Assert.NotNull(user);
            Assert.Equal("Customer", result.Role);
            Assert.Equal("test@gmail.com", result.Email);
            Assert.NotEmpty(result.Token);
            Assert.NotNull(await context.Customers
                .FirstOrDefaultAsync(c => c.Email == "test@gmail.com"));
        }
        finally
        {
            await context.DisposeAsync();
        }
    }

    [Fact]
    public async Task RegisterAsync_RejectsDuplicateEmail()
    {
        var (context, service) = CreateService();

        try
        {
            var request = new RegisterRequestDto
            {
                FullName = "Test Customer",
                Email = "test@gmail.com",
                Password = "Customer@123"
            };

            await service.RegisterAsync(request);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.RegisterAsync(request));
        }
        finally
        {
            await context.DisposeAsync();
        }
    }

    [Fact]
    public async Task RegisterAsync_StoresHashedPassword()
    {
        var (context, service) = CreateService();

        try
        {
            const string password = "Customer@123";

            await service.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Test Customer",
                Email = "test@gmail.com",
                Password = password
            });

            var user = await context.Users.FirstAsync();

            Assert.NotEqual(password, user.PasswordHash);
            Assert.True(BCrypt.Net.BCrypt.Verify(
                password, user.PasswordHash));
        }
        finally
        {
            await context.DisposeAsync();
        }
    }

    [Fact]
    public async Task LoginAsync_ReturnsTokenForValidCredentials()
    {
        var (context, service) = CreateService();

        try
        {
            await service.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Test Customer",
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            var result = await service.LoginAsync(new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            Assert.NotNull(result);
            Assert.Equal("Customer", result.Role);
            Assert.NotEmpty(result.Token);
        }
        finally
        {
            await context.DisposeAsync();
        }
    }

    [Fact]
    public async Task LoginAsync_ReturnsNullForInvalidPassword()
    {
        var (context, service) = CreateService();

        try
        {
            await service.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Test Customer",
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            var result = await service.LoginAsync(new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "WrongPassword@123"
            });

            Assert.Null(result);
        }
        finally
        {
            await context.DisposeAsync();
        }
    }

    [Fact]
    public async Task LoginAsync_RejectsInactiveUser()
    {
        var (context, service) = CreateService();

        try
        {
            await service.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Test Customer",
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            var user = await context.Users.FirstAsync();
            user.IsActive = false;
            await context.SaveChangesAsync();

            var result = await service.LoginAsync(new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            Assert.Null(result);
        }
        finally
        {
            await context.DisposeAsync();
        }
    }

    [Fact]
    public async Task LoginAsync_GeneratesJwtWithCorrectClaims()
    {
        var (context, service) = CreateService();

        try
        {
            await service.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Test Customer",
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            var result = await service.LoginAsync(new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "Customer@123"
            });

            Assert.NotNull(result);

            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(result.Token);

            Assert.Contains(token.Claims, claim =>
                claim.Type == ClaimTypes.Email &&
                claim.Value == "test@gmail.com");

            Assert.Contains(token.Claims, claim =>
                claim.Type == ClaimTypes.Role &&
                claim.Value == "Customer");

            Assert.True(token.ValidTo > DateTime.UtcNow);
        }
        finally
        {
            await context.DisposeAsync();
        }
    }
}
