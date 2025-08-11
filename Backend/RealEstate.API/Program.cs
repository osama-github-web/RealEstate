// using Microsoft.EntityFrameworkCore;
// using RealEstate.Application.Interfaces;
// using RealEstate.Application.Services;
// using RealEstate.Infrastructure.Data;
// using RealEstate.Application.Mapping;

// var builder = WebApplication.CreateBuilder(args);

// // Force HTTPS in development
// if (builder.Environment.IsDevelopment())
// {
//     builder.WebHost.UseUrls("http://localhost:5000;https://localhost:5001");
// }

// // Add services to the container.
// builder.Services.AddControllers();
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
//     { 
//         Title = "Real Estate API", 
//         Version = "v1",
//         Description = "A comprehensive Real Estate Search Portal API"
//     });
    
//     // Add JWT authentication to Swagger
//     c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
//     {
//         Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
//         Name = "Authorization",
//         In = Microsoft.OpenApi.Models.ParameterLocation.Header,
//         Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });
    
//     c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
//     {
//         {
//             new Microsoft.OpenApi.Models.OpenApiSecurityScheme
//             {
//                 Reference = new Microsoft.OpenApi.Models.OpenApiReference
//                 {
//                     Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 },
//                 Scheme = "oauth2",
//                 Name = "Bearer",
//                 In = Microsoft.OpenApi.Models.ParameterLocation.Header,
//             },
//             new List<string>()
//         }
//     });
// });

// // Add CORS
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowReactApp", policy =>
//     {
//         policy
//               .WithOrigins("http://localhost:3000", "http://localhost:5000", "https://localhost:5001")
//               .AllowAnyHeader()
//               .AllowAnyMethod()
//               .AllowCredentials();
//     });
    
//     // Add a more permissive policy for development/testing
//     options.AddPolicy("AllowAll", policy =>
//     {
//         policy
//               .AllowAnyOrigin()
//               .AllowAnyHeader()
//               .AllowAnyMethod();
//     });
// });

// // Add DbContext
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// // Add AutoMapper
// builder.Services.AddAutoMapper(typeof(MappingProfile));

// // Add Services
// builder.Services.AddScoped<IAuthService, AuthService>();
// builder.Services.AddScoped<IPropertyService, PropertyService>();

// // Add JWT Configuration
// builder.Services.AddAuthentication("Bearer")
//     .AddJwtBearer("Bearer", options =>
//     {
//         options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
//         {
//             ValidateIssuerSigningKey = true,
//             IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
//                 System.Text.Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere12345678901234567890")),
//             ValidateIssuer = false,
//             ValidateAudience = false,
//             ClockSkew = TimeSpan.Zero
//         };
//     });

// builder.Services.AddAuthorization();

// var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI(c =>
//     {
//         c.SwaggerEndpoint("/swagger/v1/swagger.json", "Real Estate API v1");
//         c.RoutePrefix = "swagger";
//         c.DisplayRequestDuration();
//         c.EnableDeepLinking();
//         c.EnableFilter();
//         c.ShowExtensions();
//     });
// }


// // Use different CORS policies based on environment
// if (app.Environment.IsDevelopment())
// {
//     app.UseCors("AllowAll"); // More permissive for development/testing
// }
// else
// {
//     app.UseCors("AllowReactApp"); // Restricted for production
// }

// app.UseHttpsRedirection();

// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();

// // Initialize database
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//     await DbInitializer.InitializeAsync(context);
// }

// app.Run();

///////////////////////////////////////////////////////////////////////////////
/// 
// using Microsoft.EntityFrameworkCore;
// using RealEstate.Application.Interfaces;
// using RealEstate.Application.Services;
// using RealEstate.Infrastructure.Data;
// using RealEstate.Application.Mapping;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;

// var builder = WebApplication.CreateBuilder(args);

// // Force HTTPS in development
// // NOTE: If your React app calls HTTP in dev, forcing HTTPS here might break CORS unless your frontend uses HTTPS too.
// if (builder.Environment.IsDevelopment())
// {
//     builder.WebHost.UseUrls("http://localhost:5000", "https://localhost:5001");
// }

// // Add services to the container.
// builder.Services.AddControllers();
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
//     { 
//         Title = "Real Estate API", 
//         Version = "v1",
//         Description = "A comprehensive Real Estate Search Portal API"
//     });
    
//     // Add JWT authentication to Swagger
//     c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
//     {
//         Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
//         Name = "Authorization",
//         In = Microsoft.OpenApi.Models.ParameterLocation.Header,
//         Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });
    
//     c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
//     {
//         {
//             new Microsoft.OpenApi.Models.OpenApiSecurityScheme
//             {
//                 Reference = new Microsoft.OpenApi.Models.OpenApiReference
//                 {
//                     Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 }
//             },
//             new List<string>()
//         }
//     });
// });

// // Add CORS - must be applied before Authentication
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowReactApp", policy =>
//     {
//         policy
//             .WithOrigins("http://localhost:3000") // Only allow your frontend in prod
//             .AllowAnyHeader()
//             .AllowAnyMethod()
//             .AllowCredentials();
//     });

//     options.AddPolicy("AllowAll", policy =>
//     {
//         policy
//             .AllowAnyOrigin()
//             .AllowAnyHeader()
//             .AllowAnyMethod();
//     });
// });

// // Add DbContext
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// // Add AutoMapper
// builder.Services.AddAutoMapper(typeof(MappingProfile));

// // Add Services
// builder.Services.AddScoped<IAuthService, AuthService>();
// builder.Services.AddScoped<IPropertyService, PropertyService>();

// // Add JWT Configuration - IMPORTANT: Use JwtBearerDefaults.AuthenticationScheme instead of hardcoding "Bearer"
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options =>
//     {
//         options.RequireHttpsMetadata = false; // Allow HTTP in dev (important if your frontend calls http://localhost:5000)
//         options.SaveToken = true;
//         options.TokenValidationParameters = new TokenValidationParameters
//         {
//             ValidateIssuerSigningKey = true,
//             IssuerSigningKey = new SymmetricSecurityKey(
//                 Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere1234567890")),
//             ValidateIssuer = false,
//             ValidateAudience = false,
//             ClockSkew = TimeSpan.Zero // No extra time tolerance for expired tokens
//         };
//     });

// builder.Services.AddAuthorization();

// var app = builder.Build();

// // Configure middleware order — CORS must be before authentication
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI(c =>
//     {
//         c.SwaggerEndpoint("/swagger/v1/swagger.json", "Real Estate API v1");
//         c.RoutePrefix = "swagger";
//     });

//     app.UseCors("AllowAll"); // Permissive for development
// }
// else
// {
//     app.UseCors("AllowReactApp");
// }

// app.UseHttpsRedirection();

// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();

// // Initialize database
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//     await DbInitializer.InitializeAsync(context);
// }

// app.Run();

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/// 
/// 
// using Microsoft.EntityFrameworkCore;
// using RealEstate.Application.Interfaces;
// using RealEstate.Application.Services;
// using RealEstate.Infrastructure.Data;
// using RealEstate.Application.Mapping;
// using Microsoft.OpenApi.Models;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;

// var builder = WebApplication.CreateBuilder(args);

// // Force HTTPS in development
// if (builder.Environment.IsDevelopment())
// {
//     builder.WebHost.UseUrls("http://localhost:5000;https://localhost:5001");
// }

// // Add services to the container
// builder.Services.AddControllers();
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new OpenApiInfo
//     {
//         Title = "Real Estate API",
//         Version = "v1",
//         Description = "A comprehensive Real Estate Search Portal API"
//     });

//     // Add JWT authentication to Swagger
//     c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//     {
//         Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
//         Name = "Authorization",
//         In = ParameterLocation.Header,
//         Type = SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });

//     c.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference
//                 {
//                     Type = ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 },
//                 Scheme = "oauth2",
//                 Name = "Bearer",
//                 In = ParameterLocation.Header
//             },
//             new List<string>()
//         }
//     });
// });

// // ✅ CORS configuration
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowReactApp", policy =>
//     {
//         policy
//             .WithOrigins("http://localhost:3000") // React dev server
//             .AllowAnyMethod()
//             .AllowAnyHeader() // Includes Authorization + Content-Type
//             .AllowCredentials();
//     });

//     // Permissive policy for development/testing
//     options.AddPolicy("AllowAll", policy =>
//     {
//         policy
//             .AllowAnyOrigin()
//             .AllowAnyMethod()
//             .AllowAnyHeader();
//     });
// });

// // DB Context
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// // AutoMapper
// builder.Services.AddAutoMapper(typeof(MappingProfile));

// // Services
// builder.Services.AddScoped<IAuthService, AuthService>();
// builder.Services.AddScoped<IPropertyService, PropertyService>();

// // JWT Authentication
// builder.Services.AddAuthentication("Bearer")
//     .AddJwtBearer("Bearer", options =>
//     {
//         options.TokenValidationParameters = new TokenValidationParameters
//         {
//             ValidateIssuerSigningKey = true,
//             IssuerSigningKey = new SymmetricSecurityKey(
//                 Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere12345678901234567890")),
//             ValidateIssuer = false,
//             ValidateAudience = false,
//             ClockSkew = TimeSpan.Zero
//         };
//     });

// builder.Services.AddAuthorization();

// var app = builder.Build();

// // Middleware order matters for CORS
// // if (app.Environment.IsDevelopment())
// // {
//     app.UseSwagger();
//     app.UseSwaggerUI(c =>
//     {
//         c.SwaggerEndpoint("/swagger/v1/swagger.json", "Real Estate API v1");
//         c.RoutePrefix = "swagger";
//     });

//     app.UseCors("AllowAll");
// // }
// // else
// // {
// //     app.UseCors("AllowReactApp");
// // }

// // app.UseHttpsRedirection();

// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();

// // DB Initialization
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//     await DbInitializer.InitializeAsync(context);
// }

// app.Run();



using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Interfaces;
using RealEstate.Application.Services;
using RealEstate.Infrastructure.Data;
using RealEstate.Application.Mapping;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- Database Context using SQL Server ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- AutoMapper for DTO mapping ---
builder.Services.AddAutoMapper(typeof(MappingProfile));

// --- Dependency Injection for your custom services ---
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPropertyService, PropertyService>();

// --- CORS Configuration ---
// This policy allows your React app (running on localhost:3000) to communicate with the API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            // .WithOrigins("http://localhost:3000") // The URL of your React development server
            .AllowAnyOrigin()   
            .AllowAnyMethod()   // Allows GET, POST, PUT, DELETE, etc.
            .AllowAnyHeader();  // Allows headers like Content-Type and Authorization
    });
});

// --- JWT Authentication Setup ---
// CRITICAL: Read the secret key from appsettings.json to ensure consistency.
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey))
{
    // This check prevents the app from running with a missing key, avoiding hard-to-debug errors.
    throw new InvalidOperationException("JWT secret key is not configured in appsettings.json under 'Jwt:Key'");
}
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(options =>
{
    // Set Bearer as the default scheme for authentication.
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Can be set to true in production if desired
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateIssuer = false,     // For development. In production, set to true and define in appsettings.
        ValidateAudience = false,   // For development. In production, set to true and define in appsettings.
        ClockSkew = TimeSpan.Zero   // Ensures tokens expire exactly on time.
    };
});

builder.Services.AddAuthorization();

// --- Swagger/OpenAPI Configuration for API documentation ---
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Real Estate API", Version = "v1" });
    // This setup allows you to test authenticated endpoints from the Swagger UI.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http, // Use Http type for Bearer scheme
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token. Example: \"Bearer 12345abcdef\""
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// --- Configure the HTTP request pipeline (Middleware) ---
// The order of middleware is very important!
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Real Estate API v1"));
}

// Use the specific CORS policy. This should come before Authentication/Authorization.
app.UseCors("AllowReactApp");

// This middleware authenticates the user by validating the token.
app.UseAuthentication();

// This middleware authorizes the now-authenticated user to access specific endpoints.
app.UseAuthorization();

app.MapControllers();

// --- Database Initialization ---
// This ensures the database is created and seeded on startup.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.EnsureCreatedAsync();
    await DbInitializer.InitializeAsync(context);
}

app.Run();
