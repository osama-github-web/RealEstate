// Configuration for the Real Estate Frontend Application

export const config = {
  // API Configuration - matches backend settings
  apiUrl: process.env.REACT_APP_API_URL || 'http://localhost:5000/api',
  
  // Backend URLs for different environments
  development: {
    apiUrl: 'http://localhost:5000/api',
    httpsApiUrl: 'https://localhost:5001/api', // If using HTTPS
  },
  
  production: {
    apiUrl: 'https://your-production-api.com/api', // Update for production
  },

  // JWT Configuration
  tokenKey: 'token',
  tokenExpiry: 7 * 24 * 60 * 60 * 1000, // 7 days in milliseconds

  // Pagination
  defaultPageSize: 10,
  maxPageSize: 50,

  // App Information
  appName: 'Real Estate Portal',
  version: '1.0.0',
};

// Get current environment configuration
export const getCurrentConfig = () => {
  const env = process.env.NODE_ENV || 'development';
  
  // For development, explicitly use HTTP not HTTPS
  if (env === 'development') {
    return {
      ...config,
      apiUrl: config.development.apiUrl, // Force HTTP URL
    };
  }
  
  return {
    ...config,
    ...(config[env] || {}),
  };
};

export default config;
