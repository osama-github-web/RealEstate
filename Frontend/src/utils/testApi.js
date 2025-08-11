// Simple API test utility to debug connection issues

export const testApiConnection = async () => {
  const baseUrls = [
    'http://localhost:5000/api',
    'https://localhost:5001/api',
    'http://localhost:7001/api',
    'https://localhost:7001/api'
  ];

  console.log('🔍 Testing API connections...');
  
  for (const baseUrl of baseUrls) {
    try {
      const response = await fetch(`${baseUrl}/properties?page=1&pageSize=1`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json'
        }
      });
      
      console.log(`✅ ${baseUrl} - Status: ${response.status}`);
      if (response.ok) {
        const data = await response.json();
        console.log(`   Response:`, data);
        return baseUrl; // Return the working URL
      }
    } catch (error) {
      console.log(`❌ ${baseUrl} - Error:`, error.message);
    }
  }
  
  return null;
};

export const testAuthEndpoint = async (baseUrl, token) => {
  try {
    const response = await fetch(`${baseUrl}/auth/validate`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      }
    });
    
    console.log(`🔐 Auth test for ${baseUrl} - Status: ${response.status}`);
    const data = await response.json();
    console.log(`   Auth response:`, data);
    return response.ok;
  } catch (error) {
    console.log(`❌ Auth test failed for ${baseUrl}:`, error.message);
    return false;
  }
};

export const testFavoritesEndpoint = async (baseUrl, token) => {
  try {
    const response = await fetch(`${baseUrl}/favorites`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      }
    });
    
    console.log(`⭐ Favorites test for ${baseUrl} - Status: ${response.status}`);
    const data = await response.json();
    console.log(`   Favorites response:`, data);
    return response.ok;
  } catch (error) {
    console.log(`❌ Favorites test failed for ${baseUrl}:`, error.message);
    return false;
  }
};

