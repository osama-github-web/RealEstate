using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Application.Interfaces;
using RealEstate.Core.DTOs;
using RealEstate.Core.Entities;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Application.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            throw new InvalidOperationException("User with this email already exists");
        }

        // Create new user
        var user = new User
        {
            Email = request.Email,
            PasswordHash = HashPassword(request.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Generate JWT token
        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            Token = token,
            Email = user.Email,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid email or password");
        }

        // Generate JWT token
        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            Token = token,
            Email = user.Email,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            Console.WriteLine("Starting token validation...");
            
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("Token is null or empty");
                return false;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtKey = _configuration["Jwt:Key"];
            
            Console.WriteLine($"JWT Key configured: {!string.IsNullOrEmpty(jwtKey)}");
            
            if (string.IsNullOrEmpty(jwtKey))
            {
                Console.WriteLine("JWT key not configured");
                throw new InvalidOperationException("JWT key not configured");
            }

            var key = Encoding.ASCII.GetBytes(jwtKey);
            Console.WriteLine($"Key length: {key.Length} bytes");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);
            
            Console.WriteLine($"Token validation successful. Claims count: {principal.Claims.Count()}");
            
            // Log claims for debugging
            foreach (var claim in principal.Claims)
            {
                Console.WriteLine($"Claim - Type: {claim.Type}, Value: {claim.Value}");
            }

            return true;
        }
        catch (SecurityTokenExpiredException ex)
        {
            Console.WriteLine($"Token expired: {ex.Message}");
            return false;
        }
        catch (SecurityTokenInvalidSignatureException ex)
        {
            Console.WriteLine($"Invalid token signature: {ex.Message}");
            return false;
        }
        catch (SecurityTokenException ex)
        {
            Console.WriteLine($"Security token exception: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"General exception during token validation: {ex.Message}");
            return false;
        }
    }

    public async Task<int?> GetUserIdFromTokenAsync(string token)
    {
        try
        {
            Console.WriteLine("Extracting UserId from token...");
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key not configured"));

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
            Console.WriteLine($"NameIdentifier claim found: {userIdClaim != null}");
            Console.WriteLine($"NameIdentifier claim value: {userIdClaim?.Value}");
            
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                Console.WriteLine($"Successfully extracted UserId: {userId}");
                return userId;
            }

            Console.WriteLine("Could not extract UserId from token claims");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception extracting UserId from token: {ex.Message}");
            return null;
        }
    }

    private string GenerateJwtToken(User user)
    {
        Console.WriteLine($"Generating JWT token for user ID: {user.Id}, Email: {user.Email}");
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key not configured"));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        Console.WriteLine("Claims being added to token:");
        foreach (var claim in claims)
        {
            Console.WriteLine($"  {claim.Type}: {claim.Value}");
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);
        
        Console.WriteLine($"Generated token (first 50 chars): {tokenString.Substring(0, Math.Min(50, tokenString.Length))}...");
        
        return tokenString;
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        var hashedPassword = HashPassword(password);
        return hashedPassword == hash;
    }
}
