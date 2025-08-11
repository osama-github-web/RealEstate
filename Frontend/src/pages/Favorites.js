
import React, { useState, useEffect } from 'react';
import {
  Container,
  Typography,
  Grid,
  Card,
  CardContent,
  CardMedia,
  Button,
  Box,
  Chip,
  CircularProgress,
  Alert,
  CardActions,
  CardActionArea
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import api from '../services/api';
import FavoriteIcon from '@mui/icons-material/Favorite';
import LocationOnIcon from '@mui/icons-material/LocationOn';

const Favorites = () => {
  const [favorites, setFavorites] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const { user, loading: authLoading } = useAuth();
  const navigate = useNavigate();

  // Helper for safe error messages
  const getErrorMessage = (err, fallback) => {
    return err?.response?.data?.message || err?.message || fallback;
  };

  // Load favorites when authenticated
  useEffect(() => {
    if (!authLoading && user) {
      loadFavorites();
    }
    // Redirect unauthenticated users only once here
    else if (!authLoading && !user) {
      navigate('/login', { state: { from: { pathname: '/favorites' } } });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [authLoading, user]);

  const loadFavorites = async () => {
    try {
      setLoading(true);
      setError('');

      console.log('Loading user favorites...');
      const response = await api.get('/favorites', { withCredentials: false });

      setFavorites(response.data || []);
      console.log(
        'Favorites loaded successfully:',
        response.data?.length || 0,
        'items'
      );
    } catch (err) {
      console.error('Failed to load favorites:', err);

      if (err.response?.status === 401) {
        setError('Your session has expired. Please log in again.');
        setTimeout(() => {
          navigate('/login', { state: { from: { pathname: '/favorites' } } });
        }, 2000);
      } else if (err.response?.status === 403) {
        setError('You do not have permission to access this resource.');
      } else {
        setError(getErrorMessage(err, 'Failed to load favorites. Please try again.'));
      }
    } finally {
      setLoading(false);
    }
  };

  const handleRemoveFavorite = async (propertyId) => {
    try {
      // Use DELETE for removal
      await api.post(`/favorites/${propertyId}`, { withCredentials: false });

      // Optimistic update
      setFavorites((prev) => prev.filter((p) => p.id !== propertyId));
    } catch (err) {
      console.error('Failed to remove favorite:', err);

      if (err.response?.status === 401) {
        setError('Your session has expired. Please log in again.');
        setTimeout(() => {
          navigate('/login', { state: { from: { pathname: '/favorites' } } });
        }, 2000);
      } else {
        setError(getErrorMessage(err, 'Failed to remove favorite. Please try again.'));
      }
    }
  };

  const handlePropertyClick = (propertyId) => {
    navigate(`/property/${propertyId}`);
  };

  // Show loader during auth check or data load
  if (authLoading || loading) {
    return (
      <Container sx={{ mt: 4, textAlign: 'center' }}>
        <CircularProgress />
        <Typography variant="body1" sx={{ mt: 2 }}>
          {authLoading
            ? 'Verifying authentication...'
            : 'Loading your favorites...'}
        </Typography>
      </Container>
    );
  }

  // Don't render if user is not authenticated
  if (!user) {
    return null;
  }

  return (
    <Container maxWidth="lg" sx={{ mt: 4, mb: 4 }}>
      <Typography variant="h4" gutterBottom>
        My Favorite Properties
      </Typography>

      {error && (
        <Alert
          severity="error"
          sx={{ mb: 2 }}
          action={
            <Box sx={{ display: 'flex', gap: 1 }}>
              {error.includes('Failed to load favorites') && (
                <Button color="inherit" size="small" onClick={loadFavorites}>
                  Retry
                </Button>
              )}
            </Box>
          }
        >
          {error}
        </Alert>
      )}

      {favorites.length === 0 ? (
        <Box sx={{ textAlign: 'center', mt: 8 }}>
          <Typography variant="h6" color="text.secondary" gutterBottom>
            No favorite properties yet
          </Typography>
          <Typography variant="body1" color="text.secondary" sx={{ mb: 3 }}>
            Start exploring properties and save your favorites!
          </Typography>
          <Button
            variant="contained"
            size="large"
            onClick={() => navigate('/')}
          >
            Browse Properties
          </Button>
        </Box>
      ) : (
        <Grid container spacing={3}>
          {favorites.map((property, index) => (
            <Grid item xs={12} sm={6} md={4} key={`${property.id}-${index}`}>
              <Card sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
                <CardActionArea onClick={() => handlePropertyClick(property.id)}>
                  <CardMedia
                    component="img"
                    height="200"
                    image={
                      property.imageUrls?.length > 0
                        ? property.imageUrls[0]
                        : 'https://via.placeholder.com/400x200?text=No+Image'
                    }
                    alt={property.title || 'Property'}
                  />
                  <CardContent sx={{ flexGrow: 1 }}>
                    <Typography variant="h6" gutterBottom>
                      {property.title || 'Untitled Property'}
                    </Typography>
                    <Box sx={{ display: 'flex', alignItems: 'center', mb: 1 }}>
                      <LocationOnIcon
                        sx={{ mr: 1, fontSize: 'small', color: 'text.secondary' }}
                      />
                      <Typography variant="body2" color="text.secondary">
                        {`${property.address || ''}${property.suburb ? `, ${property.suburb}` : ''}`}
                      </Typography>
                    </Box>
                    <Typography variant="h6" color="primary" gutterBottom>
                      {typeof property.price === 'number'
                        ? `$${property.price.toLocaleString()}${
                            property.listingType === 'Rent' ? '/week' : ''
                          }`
                        : 'Price on request'}
                    </Typography>
                    <Box sx={{ display: 'flex', gap: 1, mb: 2 }}>
                      <Chip label={`${property.bedrooms || 0} beds`} size="small" />
                      <Chip label={`${property.bathrooms || 0} baths`} size="small" />
                      <Chip label={`${property.carSpots || 0} cars`} size="small" />
                      <Chip
                        label={property.listingType || 'N/A'}
                        size="small"
                        color={
                          property.listingType === 'Sale'
                            ? 'primary'
                            : 'secondary'
                        }
                      />
                    </Box>
                  </CardContent>
                </CardActionArea>
                <CardActions>
                  <Button
                    variant="outlined"
                    color="error"
                    fullWidth
                    startIcon={<FavoriteIcon />}
                    onClick={() => handleRemoveFavorite(property.id)}
                  >
                    Remove from Favorites
                  </Button>
                </CardActions>
              </Card>
            </Grid>
          ))}
        </Grid>
      )}
    </Container>
  );
};

export default Favorites;
