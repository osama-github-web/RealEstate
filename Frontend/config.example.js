// Configuration Example
// Copy this file to config.js and update the values as needed

export const config = {
  // API Configuration
  apiUrl: process.env.REACT_APP_API_URL || 'https://localhost:5001/api',
  
  // For production, you might use:
  // apiUrl: 'https://your-api-domain.com/api',
  
  // For different environments:
  // Development: 'https://localhost:7001/api'
  // Staging: 'https://staging-api.yourdomain.com/api'
  // Production: 'https://api.yourdomain.com/api'
  
  // JWT Configuration
  tokenKey: 'token',
  tokenExpiry: 7 * 24 * 60 * 60 * 1000, // 7 days in milliseconds
  
  // Pagination
  defaultPageSize: 10,
  maxPageSize: 50
};

export default config;
