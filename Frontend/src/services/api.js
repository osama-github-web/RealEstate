import axios from 'axios';

// Force HTTP URL for development - this fixes the HTTPS/HTTP mismatch
const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5000/api';

// Debug: Log the configuration being used
console.log('API Configuration:', {
  environment: process.env.NODE_ENV,
  apiUrl: API_BASE_URL,
  envVar: process.env.REACT_APP_API_URL
});

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  withCredentials: false, // Set to false since we're using different ports
  timeout: 10000, // 10 second timeout
});

// Add auth token to requests if available
api.interceptors.request.use(
  (config) => {
    // Ensure headers object exists
    if (!config.headers) {
      config.headers = {};
    }
    
    const token = localStorage.getItem('token');
    const email = localStorage.getItem('userEmail');
    const userId = localStorage.getItem('userId');
    
    console.log('=== API REQUEST INTERCEPTOR ===');
    console.log('Request details:', {
      url: config.url,
      method: config.method?.toUpperCase(),
      baseURL: config.baseURL,
      fullURL: `${config.baseURL}${config.url}`,
      hasToken: !!token,
      tokenPreview: token ? `${token.substring(0, 30)}...` : 'none',
      tokenLength: token ? token.length : 0,
      hasEmail: !!email,
      hasUserId: !!userId,
      existingHeaders: config.headers
    });
    
    if (token && token.trim() !== '') {
      // Force set the Authorization header
      config.headers['Authorization'] = `Bearer ${token}`;
      config.headers.Authorization = `Bearer ${token}`;
      
      console.log('✅ Authorization header set successfully:', `Bearer ${token.substring(0, 30)}...`);
      console.log('Final headers:', config.headers);
    } else {
      console.warn('❌ No valid token found in localStorage');
      console.log('Token value:', token);
      console.log('Request will be sent without authentication');
      
      // Remove any existing Authorization header
      delete config.headers['Authorization'];
      delete config.headers.Authorization;
    }
    
    console.log('=== END REQUEST INTERCEPTOR ===');
    return config;
  },
  (error) => {
    console.error('❌ Request interceptor error:', error);
    return Promise.reject(error);
  }
);

// Handle token expiration
api.interceptors.response.use(
  (response) => {
    console.log('API Response Success:', {
      url: response.config?.url,
      status: response.status,
      data: response.data
    });
    return response;
  },
  (error) => {
    console.error('API Response Error:', {
      url: error.config?.url,
      method: error.config?.method?.toUpperCase(),
      status: error.response?.status,
      statusText: error.response?.statusText,
      data: error.response?.data,
      message: error.message,
      headers: error.response?.headers,
      requestHeaders: error.config?.headers
    });
    
    if (error.response?.status === 401) {
      // Don't auto-redirect for certain endpoints that handle their own 401s
      const url = error.config?.url;
      const isLoginEndpoint = url?.includes('/auth/login');
      const isRegisterEndpoint = url?.includes('/auth/register');
      
      console.log('401 Error Analysis:', {
        url,
        isLoginEndpoint,
        isRegisterEndpoint,
        willAutoRedirect: !isLoginEndpoint && !isRegisterEndpoint
      });
      
      // Only auto-redirect if not auth endpoints (they handle their own 401s)
      // And only if the token is actually invalid (don't redirect for temporary network issues)
      if (!isLoginEndpoint && !isRegisterEndpoint) {
        // Let the calling component handle the 401 error first
        // Only clear auth data if this is a genuine auth failure
        const errorMessage = error.response?.data?.message || '';
        const isTokenExpired = errorMessage.toLowerCase().includes('token') || 
                              errorMessage.toLowerCase().includes('unauthorized') ||
                              errorMessage.toLowerCase().includes('expired');
        
        if (isTokenExpired) {
          console.log('401 Unauthorized - token expired, clearing auth data');
          localStorage.removeItem('token');
          localStorage.removeItem('userEmail');
          localStorage.removeItem('userId');
          
          // Use a slight delay to allow React state to update before redirect
          setTimeout(() => {
            if (!window.location.pathname.includes('/login') && !window.location.pathname.includes('/register')) {
              window.location.href = '/login';
            }
          }, 100);
        }
      }
    }
    return Promise.reject(error);
  }
);

// Utility function to get auth headers manually (backup method)
export const getAuthHeaders = () => {
  const token = localStorage.getItem('token');
  console.log('Token:', token); 
  if (token && token.trim() !== '') {
    return {
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    };
  }
  
  return {
    'Content-Type': 'application/json'
  };
};

// Utility function to make authenticated requests manually
export const makeAuthenticatedRequest = async (method, url, data = null) => {
  const headers = getAuthHeaders();
  
  console.log('=== MANUAL AUTHENTICATED REQUEST ===');
  console.log('Method:', method);
  console.log('URL:', url);
  console.log('Headers:', headers);
  console.log('Data:', data);
  debugger;
  const config = {
    method,
    url,
    headers,
    ...(data && { data })
  };
  
  return api.request(config);
};

export default api;
