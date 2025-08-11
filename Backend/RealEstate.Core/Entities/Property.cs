using System.ComponentModel.DataAnnotations;

namespace RealEstate.Core.Entities;

public class Property
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    public string City { get; set; } = string.Empty;
    
    [Required]
    public string Suburb { get; set; } = string.Empty;
    
    [Required]
    public decimal Price { get; set; }
    
    [Required]
    public ListingType ListingType { get; set; }
    
    [Required]
    [Range(0, 10)]
    public int Bedrooms { get; set; }
    
    [Required]
    [Range(0, 10)]
    public int Bathrooms { get; set; }
    
    [Required]
    [Range(0, 10)]
    public int CarSpots { get; set; }
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    public string ImageUrls { get; set; } = string.Empty; // JSON array as string
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}

public enum ListingType
{
    Rent,
    Sale
}
