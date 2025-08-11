using RealEstate.Core.DTOs;

namespace RealEstate.Application.Interfaces;

public interface IPropertyService
{
    Task<PropertySearchResponse> SearchPropertiesAsync(PropertySearchDto searchDto, int? userId = null);
    Task<PropertyDetailDto?> GetPropertyByIdAsync(int id, int? userId = null);
    Task<List<PropertyDto>> GetUserFavoritesAsync(int userId);
    Task<bool> ToggleFavoriteAsync(int propertyId, int userId);
    Task<bool> IsFavoriteAsync(int propertyId, int userId);
}
