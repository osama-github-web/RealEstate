import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Container,
  Grid,
  Card,
  CardContent,
  Typography,
  Button,
  Box,
  Chip,
  ImageList,
  ImageListItem,
  CircularProgress,
  Alert,
  Divider
} from '@mui/material';
import { useAuth } from '../contexts/AuthContext';
import api, { makeAuthenticatedRequest, getAuthHeaders } from '../services/api';
import FavoriteIcon from '@mui/icons-material/Favorite';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import { debugAuthState } from '../utils/authDebug';

const PropertyDetail = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { user, loading: authLoading } = useAuth();
  
  const [property, setProperty] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [favoriteLoading, setFavoriteLoading] = useState(false);

  useEffect(() => {
    const loadProperty = async () => {
      if (!id) return;
      
      try {
        setLoading(true);
        setError('');
        console.log(`Loading property details for ID: ${id}`);
        const response = await api.get(`/properties/${id}`);
        setProperty(response.data);
        console.log('Property loaded successfully:', response.data);
      } catch (err) {
        setError('Failed to load property details');
        console.error('Property load error:', err);
      } finally {
        setLoading(false);
      }
    };

    loadProperty();
  }, [id]); // Only re-run when id changes

  const handleFavoriteToggle = async () => {
    // Check if auth is still loading
    if (authLoading) {
      console.log('Authentication still loading, please wait...');
      return;
    }
    
    if (!user) {
      console.log('No user found, redirecting to login');
      navigate('/login', { state: { from: { pathname: `/property/${id}` } } });
      return;
    }

    // Debug: Check token and user state
    console.log('=== FAVORITE TOGGLE ATTEMPT ===');
    debugAuthState();
    
    // Additional debug: Check manual auth headers
    const manualHeaders = getAuthHeaders();
    console.log('Manual auth headers:', manualHeaders);

    setFavoriteLoading(true);
    
    // Store the current state for potential revert
    const previousFavoriteState = property.isFavorite;
    const previousTotalFavorites = property.totalFavorites || 0;
    
    try {
      // Optimistically update the UI first
      setProperty(prevProperty => ({
        ...prevProperty,
        isFavorite: !prevProperty.isFavorite,
        totalFavorites: !prevProperty.isFavorite 
          ? (prevProperty.totalFavorites || 0) + 1 
          : Math.max((prevProperty.totalFavorites || 0) - 1, 0)
      }));

      // Make the API call with explicit authentication
      console.log('Attempting API call with multiple methods...');
      
      // Method 1: Try normal axios call (should work with interceptor)
      let response;
      try {
        console.log('Method 1: Using normal axios with interceptor');
        response = await api.post(`/favorites/${id}`);
        console.log('✅ Method 1 successful');
      } catch (interceptorError) {
        console.log('❌ Method 1 failed, trying manual method');
        console.log('Interceptor error:', interceptorError);
        
        // Method 2: Manual authenticated request as backup
        console.log('Method 2: Using manual authentication');
        response = await makeAuthenticatedRequest('POST', `/favorites/${id}`);
        console.log('✅ Method 2 successful');
      }
      
      // Update with the actual response from the server
      if (response.data) {
        setProperty(prevProperty => ({
          ...prevProperty,
          isFavorite: response.data.isFavorite
        }));
        
        console.log(response.data.message); // Log the server message
      }
      
    } catch (err) {
      console.error('Failed to toggle favorite:', err);
      
      // Revert the optimistic update on error
      setProperty(prevProperty => ({
        ...prevProperty,
        isFavorite: previousFavoriteState,
        totalFavorites: previousTotalFavorites
      }));
      
      // Handle authentication errors specifically
      if (err.response?.status === 401) {
        navigate('/login', { state: { from: { pathname: `/property/${id}` } } });
      } else {
        setError('Failed to save property. Please try again.');
        // Clear error after 5 seconds
        setTimeout(() => setError(''), 5000);
      }
    } finally {
      setFavoriteLoading(false);
    }
  };

  if (loading) {
    return (
      <Container sx={{ mt: 4, textAlign: 'center' }}>
        <CircularProgress />
      </Container>
    );
  }

  if (error || !property) {
    return (
      <Container sx={{ mt: 4 }}>
        <Alert severity="error">
          {error || 'Property not found'}
        </Alert>
        <Button
          startIcon={<ArrowBackIcon />}
          onClick={() => navigate('/')}
          sx={{ mt: 2 }}
        >
          Back to Search
        </Button>
      </Container>
    );
  }

  return (
    <Container maxWidth="lg" sx={{ mt: 4, mb: 4 }}>
      {/* Back Button */}
      <Button
        startIcon={<ArrowBackIcon />}
        onClick={() => navigate('/')}
        sx={{ mb: 3 }}
      >
        Back to Search
      </Button>

      {/* Error Alert */}
      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      <Grid container spacing={4}>
        {/* Property Images */}
        <Grid item xs={12} md={8}>
          <Card>
            <ImageList cols={1} rowHeight={400}>
              {property.imageUrls && property.imageUrls.length > 0 ? (
                property.imageUrls.map((image, index) => (
                  <ImageListItem key={index}>
                    <img
                      src={image}
                      alt={`${property.title} - Image ${index + 1}`}
                      loading="lazy"
                      style={{ width: '100%', height: '100%', objectFit: 'cover' }}
                    />
                  </ImageListItem>
                ))
              ) : (
                <ImageListItem>
                  <img
                    src="https://via.placeholder.com/800x400?text=No+Image+Available"
                    alt="No image available"
                    style={{ width: '100%', height: '100%', objectFit: 'cover' }}
                  />
                </ImageListItem>
              )}
            </ImageList>
          </Card>
        </Grid>

        {/* Property Details */}
        <Grid item xs={12} md={4}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 2 }}>
                <Typography variant="h4" component="h1" gutterBottom>
                  {property.title}
                </Typography>
                <Button
                  variant="outlined"
                  type="button"
                  onClick={(e) => {
                    e.preventDefault();
                    handleFavoriteToggle();
                  }}
                  disabled={favoriteLoading}
                  startIcon={
                    favoriteLoading ? (
                      <CircularProgress size={16} />
                    ) : property.isFavorite ? (
                      <FavoriteIcon color="error" />
                    ) : (
                      <FavoriteBorderIcon />
                    )
                  }
                >
                  {favoriteLoading 
                    ? 'Saving...' 
                    : property.isFavorite 
                      ? 'Saved' 
                      : 'Save'
                  }
                </Button>
              </Box>

              <Typography variant="h5" color="primary" gutterBottom>
                ${property.price.toLocaleString()}
                {property.listingType === 'Rent' && '/week'}
              </Typography>

              <Typography variant="body1" color="text.secondary" gutterBottom>
                {property.address}, {property.suburb}, {property.city}
              </Typography>

              <Divider sx={{ my: 2 }} />

              {/* Property Features */}
              <Box sx={{ display: 'flex', gap: 1, mb: 2, flexWrap: 'wrap' }}>
                <Chip label={`${property.bedrooms} beds`} color="primary" />
                <Chip label={`${property.bathrooms} baths`} color="primary" />
                <Chip label={`${property.carSpots} cars`} color="primary" />
                <Chip 
                  label={property.listingType} 
                  color={property.listingType === 'Sale' ? 'secondary' : 'default'}
                />
              </Box>

              <Divider sx={{ my: 2 }} />

              {/* Description */}
              <Typography variant="h6" gutterBottom>
                Description
              </Typography>
              <Typography variant="body2" paragraph>
                {property.description}
              </Typography>

              {/* Additional Info */}
              <Box sx={{ mt: 3 }}>
                <Typography variant="body2" color="text.secondary">
                  Listed on: {new Date(property.createdAt).toLocaleDateString()}
                </Typography>
                {property.totalFavorites > 0 && (
                  <Typography variant="body2" color="text.secondary">
                    {property.totalFavorites} people have saved this property
                  </Typography>
                )}
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Container>
  );
};

export default PropertyDetail;
