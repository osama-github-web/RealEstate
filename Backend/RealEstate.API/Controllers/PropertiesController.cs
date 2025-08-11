using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces;
using RealEstate.Core.DTOs;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly IAuthService _authService;

    public PropertiesController(IPropertyService propertyService, IAuthService authService)
    {
        _propertyService = propertyService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<PropertySearchResponse>> GetProperties([FromQuery] PropertySearchDto searchDto)
    {
        int? userId = null;
        
        // Try to get user ID from Authorization header if present
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
        {
            var token = authHeader.Substring("Bearer ".Length);
            userId = await _authService.GetUserIdFromTokenAsync(token);
        }

        var result = await _propertyService.SearchPropertiesAsync(searchDto, userId);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyDetailDto>> GetProperty(int id)
    {
        int? userId = null;
        
        // Try to get user ID from Authorization header if present
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
        {
            var token = authHeader.Substring("Bearer ".Length);
            userId = await _authService.GetUserIdFromTokenAsync(token);
        }

        var property = await _propertyService.GetPropertyByIdAsync(id, userId);
        
        if (property == null)
            return NotFound();

        return Ok(property);
    }
}
