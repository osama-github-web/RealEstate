import React, { createContext, useContext, useState, useEffect } from 'react';
import api from '../services/api';

const AuthContext = createContext();

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  
  // Debug: Log user state changes
  useEffect(() => {
    console.log('AuthContext - User state changed:', {
      user,
      loading,
      hasToken: !!localStorage.getItem('token')
    });
  }, [user, loading]);

  useEffect(() => {
    // Check if user is logged in on app start
    const token = localStorage.getItem('token');
    const email = localStorage.getItem('userEmail');
    const userId = localStorage.getItem('userId');
    
    console.log('AuthContext init - stored auth data:', {
      hasToken: !!token,
      hasEmail: !!email,
      hasUserId: !!userId
    });
    
    if (token && email) {
      // If we have stored auth data, restore user immediately without validation
      const userData = {
        token,
        email,
        userId: userId ? parseInt(userId) : null
      };
      setUser(userData);
      console.log('User restored from localStorage without validation:', userData);
      setLoading(false);
    } else {
      setLoading(false);
    }
  }, []);

  // validateToken function removed - no longer validating tokens on app start
  // Authentication state is now managed purely through login/logout actions
  // If API calls return 401, the axios interceptor will handle token cleanup

  const login = async (email, password) => {
    try {
      console.log('Attempting login for:', email);
      const response = await api.post('/auth/login', { email, password });
      const { token, email: userEmail, userId } = response.data;
      
      console.log('Login successful, storing token and setting user');
      localStorage.setItem('token', token);
      localStorage.setItem('userEmail', userEmail); // Store email for consistency
      if (userId) {
        localStorage.setItem('userId', userId.toString()); // Store userId if available
      }
      
      // Ensure consistent user object structure
      const userData = { 
        token, 
        email: userEmail,
        userId: userId || null // Handle case where userId might not be returned
      };
      setUser(userData);
      
      return { success: true };
    } catch (error) {
      console.error('Login error:', error);
      return { 
        success: false, 
        error: error.response?.data?.message || error.message || 'Login failed' 
      };
    }
  };

  const register = async (email, password, confirmPassword) => {
    try {
      const response = await api.post('/auth/register', { 
        email, 
        password, 
        confirmPassword 
      });
      const { token, email: userEmail, userId } = response.data;
      
      localStorage.setItem('token', token);
      localStorage.setItem('userEmail', userEmail); // Store email for consistency
      if (userId) {
        localStorage.setItem('userId', userId.toString()); // Store userId if available
      }
      
      // Ensure consistent user object structure
      const userData = { 
        token, 
        email: userEmail,
        userId: userId || null // Handle case where userId might not be returned
      };
      setUser(userData);
      
      return { success: true };
    } catch (error) {
      console.error('Registration error:', error);
      return { 
        success: false, 
        error: error.response?.data?.message || error.message || 'Registration failed' 
      };
    }
  };

  const logout = () => {
    // Clear all authentication-related data from localStorage
    localStorage.removeItem('token');
    localStorage.removeItem('userEmail');
    localStorage.removeItem('userId');
    setUser(null);
    console.log('User logged out and all auth data cleared');
  };

  const value = {
    user,
    login,
    register,
    logout,
    loading
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
};
