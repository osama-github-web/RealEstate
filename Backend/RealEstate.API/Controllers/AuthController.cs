using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces;
using RealEstate.Core.DTOs;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var response = await _authService.RegisterAsync(request);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // [HttpGet("validate")]
    // public async Task<ActionResult<object>> ValidateToken()
    // {
    //     try
    //     {
    //         // Debug: Check all headers
    //         Console.WriteLine("=== ALL REQUEST HEADERS ===");
    //         foreach (var header in Request.Headers)
    //         {
    //             Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value.ToArray())}");
    //         }
            
    //         var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            
    //         // Debug logging
    //         Console.WriteLine($"Auth header received: {(string.IsNullOrEmpty(authHeader) ? "null/empty" : authHeader)}");
            
    //         // Try different header names
    //         if (string.IsNullOrEmpty(authHeader))
    //         {
    //             authHeader = Request.Headers["authorization"].FirstOrDefault();
    //             Console.WriteLine($"Lowercase auth header: {authHeader ?? "null"}");
    //         }
            
    //         if (string.IsNullOrEmpty(authHeader))
    //         {
    //             authHeader = Request.Headers["AUTHORIZATION"].FirstOrDefault();
    //             Console.WriteLine($"Uppercase auth header: {authHeader ?? "null"}");
    //         }
            
    //         if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
    //         {
    //             Console.WriteLine("No valid Bearer token in Authorization header");
    //             return Unauthorized(new { 
    //                 valid = false, 
    //                 message = "No token provided",
    //                 debug = new {
    //                     authHeaderExists = !string.IsNullOrEmpty(authHeader),
    //                     authHeaderValue = authHeader ?? "null",
    //                     headerCount = Request.Headers.Count
    //                 }
    //             });
    //         }

    //         var token = authHeader.Substring("Bearer ".Length).Trim();
            
    //         if (string.IsNullOrEmpty(token))
    //         {
    //             Console.WriteLine("Token is empty after extracting from Bearer header");
    //             return Unauthorized(new { valid = false, message = "Empty token provided" });
    //         }

    //         Console.WriteLine($"Validating token: {token.Substring(0, Math.Min(token.Length, 20))}...");
    //         var isValid = await _authService.ValidateTokenAsync(token);
            
    //         if (isValid)
    //         {
    //             Console.WriteLine("Token validation successful");
    //             var userId = await _authService.GetUserIdFromTokenAsync(token);
                
    //             if (userId.HasValue)
    //             {
    //                 // Get user email from token claims
    //                 var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
    //                 var jwtToken = tokenHandler.ReadJwtToken(token);
    //                 var emailClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email);
                    
    //                 Console.WriteLine($"Token valid - UserId: {userId.Value}, Email: {emailClaim?.Value}");
                    
    //                 return Ok(new { 
    //                     valid = true, 
    //                     email = emailClaim?.Value ?? "unknown",
    //                     userId = userId.Value
    //                 });
    //             }
    //             else
    //             {
    //                 Console.WriteLine("Token valid but could not extract userId");
    //                 return Unauthorized(new { valid = false, message = "Could not extract user ID from token" });
    //             }
    //         }
    //         else
    //         {
    //             Console.WriteLine("Token validation failed");
    //             return Unauthorized(new { valid = false, message = "Invalid token" });
    //         }
    //     }
    //     catch (Exception ex)
    //     {
    //         Console.WriteLine($"Exception in ValidateToken: {ex.Message}");
    //         Console.WriteLine($"Stack trace: {ex.StackTrace}");
    //         return Unauthorized(new { valid = false, message = "Token validation error", error = ex.Message });
    //     }
    // }

    
}
