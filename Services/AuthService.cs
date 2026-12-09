
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.User;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Api.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    // REGISTER
    public async Task<AuthResponseDto> RegisterAsync(
        RegisterRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        // Check whether email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "Email is already registered.");
        }

        // Find an existing customer with this email
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == email);

        // Create customer if one does not exist
  if (customer == null)
{
    customer = new Customer
    {
        FullName = request.FullName.Trim(),
        Email = email,
        RegisteredAt = DateTime.UtcNow,
        IsActive = true
    };

    _context.Customers.Add(customer);

    // Save customer to generate CustomerId
    await _context.SaveChangesAsync();
}

        // Hash password
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(
            request.Password);

        // Create user account
        var user = new User
        {
            Email = email,
            PasswordHash = passwordHash,
            Role = "Customer",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CustomerId = customer.CustomerId
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        // Generate JWT token
        return new AuthResponseDto
        {
            UserId = user.UserId,
            Email = user.Email,
            Role = user.Role,
            Token = GenerateJwtToken(user)
        };
    }

    // LOGIN
    public async Task<AuthResponseDto?> LoginAsync(
        LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        // Check user and password
        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash))
        {
            return null;
        }

        // Check account status
        if (!user.IsActive)
        {
            return null;
        }

        return new AuthResponseDto
        {
            UserId = user.UserId,
            Email = user.Email,
            Role = user.Role,
            Token = GenerateJwtToken(user)
        };
    }

    // GENERATE JWT TOKEN
    private string GenerateJwtToken(User user)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT Key is missing.");
    Console.WriteLine(
    $"JWT key length inside AuthService: {Encoding.UTF8.GetByteCount(key)} bytes");

        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];

        var expiryMinutes = _configuration.GetValue<int>(
            "Jwt:ExpiryMinutes");

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()),

            new Claim(ClaimTypes.Email, user.Email),

            new Claim(ClaimTypes.Role, user.Role)
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
