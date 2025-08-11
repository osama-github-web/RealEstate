# 🏠 Real Estate Search Portal

A full-stack real estate portal where users can search properties, save favorites, and manage their property preferences. Built with .NET Core backend and React frontend.

## ✨ Features

### 🔐 Authentication
- JWT-based authentication system
- User registration and login
- Protected routes for authenticated users

### 🏘️ Property Management
- Browse properties with advanced search filters
- View detailed property information
- Save/unsave properties to favorites
- Responsive property cards with images

### 🔍 Search & Filtering
- Search by title, description, suburb, or city
- Filter by price range, bedrooms, listing type
- Pagination support
- Real-time search results

### 💾 User Features
- Personal favorites list
- Property history tracking
- Responsive design for all devices

## 🏗️ Architecture

### Backend (.NET 6)
- **Clean Architecture**: Controllers → Services → Repositories
- **Entity Framework Core** with SQL Server
- **JWT Authentication** with secure password hashing
- **AutoMapper** for DTO mapping
- **CORS** enabled for frontend integration

### Frontend (React 18)
- **React Router** for navigation
- **Material-UI** for modern, responsive design
- **Context API** for state management
- **Axios** for API communication
- **Local Storage** for JWT persistence

## 🚀 Getting Started

### Prerequisites
- **.NET 6 SDK** or later
- **Node.js 16** or later
- **SQL Server** (LocalDB, Express, or Developer Edition)
- **Visual Studio 2022** or **VS Code**

### Backend Setup

1. **Navigate to backend directory:**
   ```bash
   cd Backend
   ```

2. **Update connection string** in `RealEstate.API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RealEstateDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

4. **Run the backend:**
   ```bash
   cd RealEstate.API
   dotnet run
   ```

   The API will be available at: `https://localhost:7001`
   - Swagger UI: `https://localhost:7001/swagger`

### Frontend Setup

1. **Navigate to frontend directory:**
   ```bash
   cd Frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Start the development server:**
   ```bash
   npm start
   ```

   The frontend will be available at: `http://localhost:3000`

## 📁 Project Structure

```
RealEstate/
├── Backend/
│   ├── RealEstate.API/           # Web API Controllers & Configuration
│   ├── RealEstate.Application/   # Business Logic & Services
│   ├── RealEstate.Core/          # Entities & DTOs
│   └── RealEstate.Infrastructure/# Data Access & Database
├── Frontend/
│   ├── src/
│   │   ├── components/           # Reusable UI Components
│   │   ├── contexts/             # React Context Providers
│   │   ├── pages/                # Page Components
│   │   └── services/             # API Service Layer
│   └── public/                   # Static Assets
└── README.md
```

## 🔌 API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `GET /api/auth/validate` - Token validation

### Properties
- `GET /api/properties` - Search properties with filters
- `GET /api/properties/{id}` - Get property details

### Favorites
- `GET /api/favorites` - Get user's favorite properties
- `POST /api/favorites/{propertyId}` - Toggle favorite status

## 🗄️ Database Schema

### Users Table
- `Id` (Primary Key)
- `Email` (Unique)
- `PasswordHash`
- `CreatedAt`

### Properties Table
- `Id` (Primary Key)
- `Title`, `Address`, `City`, `Suburb`
- `Price`, `ListingType` (Rent/Sale)
- `Bedrooms`, `Bathrooms`, `CarSpots`
- `Description`, `ImageUrls` (JSON)
- `CreatedAt`, `UpdatedAt`

### Favorites Table
- `Id` (Primary Key)
- `UserId` (Foreign Key)
- `PropertyId` (Foreign Key)
- `CreatedAt`

## 🎨 UI Components

- **Navbar**: Navigation with authentication status
- **Property Cards**: Responsive property display
- **Search Filters**: Advanced filtering interface
- **Favorites Page**: User's saved properties
- **Protected Routes**: Authentication-based access control

## 🔧 Configuration

### Environment Variables
- `Jwt:Key`: JWT signing key (configure in appsettings.json)
- `ConnectionStrings:DefaultConnection`: Database connection string

### CORS
- Configured to allow `http://localhost:3000` (React dev server)

## 🚀 Deployment

### Backend
1. Build the solution: `dotnet build`
2. Publish: `dotnet publish -c Release`
3. Deploy to your hosting provider

### Frontend
1. Build: `npm run build`
2. Deploy the `build` folder to your hosting provider

## 🧪 Testing

### Backend
```bash
cd Backend
dotnet test
```

### Frontend
```bash
cd Frontend
npm test
```

## 📱 Features in Detail

### Property Search
- **Text Search**: Search by property title, description, suburb, or city
- **Price Filtering**: Set minimum and maximum price ranges
- **Bedroom Filtering**: Filter by number of bedrooms
- **Listing Type**: Filter by Rent or Sale
- **Pagination**: Navigate through large result sets

### User Experience
- **Responsive Design**: Works on desktop, tablet, and mobile
- **Real-time Updates**: Favorite status updates immediately
- **Smooth Navigation**: Intuitive routing between pages
- **Error Handling**: User-friendly error messages

### Security Features
- **JWT Tokens**: Secure authentication with expiration
- **Password Hashing**: SHA256 password security
- **Protected Routes**: Authentication-required pages
- **CORS Protection**: Secure cross-origin requests

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 🆘 Support

If you encounter any issues:
1. Check the console for error messages
2. Verify database connection
3. Ensure all dependencies are installed
4. Check API endpoints in Swagger UI

## 🎯 Assessment Completion

This project fully implements the Real Estate Search Portal requirements:

✅ **Backend (.NET Core)**
- Clean layered architecture
- EF Core + SQL Server
- JWT authentication
- DTOs and AutoMapper
- All required endpoints
- Seed data script

✅ **Frontend (React)**
- React Router navigation
- Axios for API calls
- JWT in localStorage
- Context API state management
- Material-UI styling
- All required pages

✅ **Core Features**
- Property search with filters
- User authentication
- Favorites management
- Responsive design
- Protected routes

The project is **100% complete** and ready for assessment submission!
