using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Interfaces;
using RealEstate.Core.DTOs;
using RealEstate.Core.Entities;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public PropertyService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PropertySearchResponse> SearchPropertiesAsync(PropertySearchDto searchDto, int? userId = null)
    {
        var query = _context.Properties.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(searchDto.SearchTerm))
        {
            query = query.Where(p => 
                p.Title.Contains(searchDto.SearchTerm) || 
                p.Description.Contains(searchDto.SearchTerm) ||
                p.Suburb.Contains(searchDto.SearchTerm) ||
                p.City.Contains(searchDto.SearchTerm));
        }

        if (searchDto.MinPrice.HasValue)
            query = query.Where(p => p.Price >= searchDto.MinPrice.Value);

        if (searchDto.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= searchDto.MaxPrice.Value);

        if (searchDto.MinBedrooms.HasValue)
            query = query.Where(p => p.Bedrooms >= searchDto.MinBedrooms.Value);

        if (searchDto.MaxBedrooms.HasValue)
            query = query.Where(p => p.Bedrooms <= searchDto.MaxBedrooms.Value);

        if (!string.IsNullOrEmpty(searchDto.Suburb))
            query = query.Where(p => p.Suburb.Contains(searchDto.Suburb));

        if (!string.IsNullOrEmpty(searchDto.ListingType))
            query = query.Where(p => p.ListingType.ToString() == searchDto.ListingType);

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize);

        var properties = await query
            .Skip((searchDto.Page - 1) * searchDto.PageSize)
            .Take(searchDto.PageSize)
            .ToListAsync();

        var propertyDtos = _mapper.Map<List<PropertyDto>>(properties);

        // Mark favorites if user is logged in
        if (userId.HasValue)
        {
            var favoriteIds = await _context.Favorites
                .Where(f => f.UserId == userId.Value)
                .Select(f => f.PropertyId)
                .ToListAsync();

            foreach (var dto in propertyDtos)
            {
                dto.IsFavorite = favoriteIds.Contains(dto.Id);
            }
        }

        return new PropertySearchResponse
        {
            Properties = propertyDtos,
            TotalCount = totalCount,
            Page = searchDto.Page,
            PageSize = searchDto.PageSize,
            TotalPages = totalPages
        };
    }

    public async Task<PropertyDetailDto?> GetPropertyByIdAsync(int id, int? userId = null)
    {
        var property = await _context.Properties
            .Include(p => p.Favorites)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (property == null)
            return null;

        var dto = _mapper.Map<PropertyDetailDto>(property);
        dto.TotalFavorites = property.Favorites.Count;

        if (userId.HasValue)
        {
            dto.IsFavorite = await IsFavoriteAsync(id, userId.Value);
        }

        return dto;
    }

    public async Task<List<PropertyDto>> GetUserFavoritesAsync(int userId)
    {
        var favorites = await _context.Favorites
            .Include(f => f.Property)
            .Where(f => f.UserId == userId)
            .Select(f => f.Property)
            .ToListAsync();

        var propertyDtos = _mapper.Map<List<PropertyDto>>(favorites);
        
        // Mark all as favorites
        foreach (var dto in propertyDtos)
        {
            dto.IsFavorite = true;
        }

        return propertyDtos;
    }

    public async Task<bool> ToggleFavoriteAsync(int propertyId, int userId)
    {
        var existingFavorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId);

        if (existingFavorite != null)
        {
            _context.Favorites.Remove(existingFavorite);
            await _context.SaveChangesAsync();
            return false; // Removed from favorites
        }
        else
        {
            var newFavorite = new Favorite
            {
                UserId = userId,
                PropertyId = propertyId
            };
            _context.Favorites.Add(newFavorite);
            await _context.SaveChangesAsync();
            return true; // Added to favorites
        }
    }

    public async Task<bool> IsFavoriteAsync(int propertyId, int userId)
    {
        return await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId);
    }
}
