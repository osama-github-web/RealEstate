using RealEstate.Core.Entities;
using System.Text.Json;

namespace RealEstate.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Seed properties if none exist
        if (!context.Properties.Any())
        {
            var properties = new List<Property>
            {
                new Property
                {
                    Title = "Modern Downtown Apartment",
                    Address = "123 Main Street",
                    City = "Sydney",
                    Suburb = "CBD",
                    Price = 850000,
                    ListingType = Core.Entities.ListingType.Sale,
                    Bedrooms = 2,
                    Bathrooms = 2,
                    CarSpots = 1,
                    Description = "Beautiful modern apartment in the heart of Sydney CBD with stunning city views.",
                    ImageUrls = JsonSerializer.Serialize(new List<string>
                    {
                        "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=800",
                        "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800"
                    })
                },
                new Property
                {
                    Title = "Family Home in Suburbs",
                    Address = "456 Oak Avenue",
                    City = "Melbourne",
                    Suburb = "Kew",
                    Price = 1200000,
                    ListingType = Core.Entities.ListingType.Sale,
                    Bedrooms = 4,
                    Bathrooms = 3,
                    CarSpots = 2,
                    Description = "Spacious family home with large backyard, perfect for growing families.",
                    ImageUrls = JsonSerializer.Serialize(new List<string>
                    {
                        "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800",
                        "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800"
                    })
                },
                new Property
                {
                    Title = "Beachfront Rental",
                    Address = "789 Beach Road",
                    City = "Gold Coast",
                    Suburb = "Surfers Paradise",
                    Price = 800,
                    ListingType = Core.Entities.ListingType.Rent,
                    Bedrooms = 3,
                    Bathrooms = 2,
                    CarSpots = 1,
                    Description = "Stunning beachfront apartment with ocean views and modern amenities.",
                    ImageUrls = JsonSerializer.Serialize(new List<string>
                    {
                        "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800",
                        "https://images.unsplash.com/photo-1449824913935-59a10b8d2000?w=800"
                    })
                },
                new Property
                {
                    Title = "Investment Property",
                    Address = "321 Investment Street",
                    City = "Brisbane",
                    Suburb = "Fortitude Valley",
                    Price = 650000,
                    ListingType = Core.Entities.ListingType.Sale,
                    Bedrooms = 2,
                    Bathrooms = 1,
                    CarSpots = 1,
                    Description = "Great investment opportunity in a growing area with high rental yield potential.",
                    ImageUrls = JsonSerializer.Serialize(new List<string>
                    {
                        "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
                        "https://images.unsplash.com/photo-1560448075-bb485b067938?w=800"
                    })
                },
                new Property
                {
                    Title = "Luxury Penthouse",
                    Address = "555 Luxury Lane",
                    City = "Perth",
                    Suburb = "Perth",
                    Price = 2500000,
                    ListingType = Core.Entities.ListingType.Sale,
                    Bedrooms = 3,
                    Bathrooms = 3,
                    CarSpots = 2,
                    Description = "Exclusive penthouse with panoramic city views and premium finishes throughout.",
                    ImageUrls = JsonSerializer.Serialize(new List<string>
                    {
                        "https://images.unsplash.com/photo-1600596544525-2c5cd97e60e8?w=800",
                        "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800"
                    })
                }
            };

            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();
        }
    }
}
