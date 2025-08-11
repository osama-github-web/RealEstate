using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces;
using RealEstate.Core.DTOs;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly IAuthService _authService;

    public FavoritesController(IPropertyService propertyService, IAuthService authService)
    {
        _propertyService = propertyService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PropertyDto>>> GetFavorites()
    {
        var userId = await GetCurrentUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var favorites = await _propertyService.GetUserFavoritesAsync(userId.Value);
        return Ok(favorites);
    }

    [HttpPost("{propertyId}")]
    public async Task<ActionResult<object>> ToggleFavorite(int propertyId)
    {
        var userId = await GetCurrentUserId();
        if (!userId.HasValue)
            return Unauthorized();

        var isFavorite = await _propertyService.ToggleFavoriteAsync(propertyId, userId.Value);
        
        return Ok(new 
        { 
            propertyId, 
            isFavorite,
            message = isFavorite ? "Added to favorites" : "Removed from favorites"
        });
    }

    private async Task<int?> GetCurrentUserId()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return null;

        var token = authHeader.Substring("Bearer ".Length);
        return await _authService.GetUserIdFromTokenAsync(token);
    }
}
