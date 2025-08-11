# 🚀 Quick Setup Guide

## ⚡ Get Running in 5 Minutes

### 1. Backend Setup
```bash
cd Backend
dotnet restore
cd RealEstate.API
dotnet run
```
✅ Backend running at: `https://localhost:7001`

### 2. Frontend Setup
```bash
cd Frontend
npm install
npm start
```
✅ Frontend running at: `http://localhost:3000`

### 3. Test the Application
- Open `http://localhost:3000` in your browser
- Register a new account
- Browse properties and save favorites
- Test the search filters

## 🔧 Troubleshooting

### Backend Issues
- **Port already in use**: Change port in `launchSettings.json`
- **Database connection**: Verify SQL Server is running
- **Build errors**: Run `dotnet clean` then `dotnet build`

### Frontend Issues
- **Port 3000 busy**: React will automatically suggest another port
- **API errors**: Check backend is running and CORS is configured
- **Build errors**: Delete `node_modules` and run `npm install` again

## 📱 Test User Flow
1. **Browse Properties** (Public)
2. **Register Account** (New user)
3. **Login** (Existing user)
4. **Save Favorites** (Authenticated)
5. **View Favorites** (Protected route)
6. **Search & Filter** (Advanced features)

## 🎯 Ready to Go!
Your Real Estate Portal is now fully functional with:
- ✅ User authentication
- ✅ Property search & filtering
- ✅ Favorites management
- ✅ Responsive design
- ✅ Protected routes

Happy coding! 🎉
