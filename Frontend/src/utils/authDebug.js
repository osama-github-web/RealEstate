// Debug utility for authentication issues
export const debugAuthState = () => {
  const token = localStorage.getItem('token');
  const email = localStorage.getItem('userEmail');
  const userId = localStorage.getItem('userId');
  
  console.log('=== AUTH DEBUG STATE ===');
  console.log('Token exists:', !!token);
  console.log('Token length:', token ? token.length : 0);
  console.log('Token preview:', token ? `${token.substring(0, 50)}...` : 'none');
  console.log('Email:', email);
  console.log('UserId:', userId);
  
  // Try to decode JWT payload (just for debugging - not secure)
  if (token) {
    try {
      const parts = token.split('.');
      if (parts.length === 3) {
        const payload = JSON.parse(atob(parts[1]));
        console.log('Token payload:', payload);
        
        // Check expiration
        if (payload.exp) {
          const expiry = new Date(payload.exp * 1000);
          const now = new Date();
          console.log('Token expires:', expiry.toISOString());
          console.log('Current time:', now.toISOString());
          console.log('Token expired:', now > expiry);
        }
      }
    } catch (e) {
      console.error('Failed to decode token:', e);
    }
  }
  console.log('=== END AUTH DEBUG ===');
};

export const clearAuthData = () => {
  localStorage.removeItem('token');
  localStorage.removeItem('userEmail');
  localStorage.removeItem('userId');
  console.log('Auth data cleared');
};
