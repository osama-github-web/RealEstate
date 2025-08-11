import React, { useState, useEffect } from 'react';
import {
  Container,
  Grid,
  Card,
  CardContent,
  CardMedia,
  Typography,
  Button,
  TextField,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Box,
  Chip,
  Pagination,
  CircularProgress,
  Alert
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import api from '../services/api';
import FavoriteIcon from '@mui/icons-material/Favorite';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';

const Home = () => {
  const [properties, setProperties] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [totalPages, setTotalPages] = useState(1);
  const [currentPage, setCurrentPage] = useState(1);
  
  const [filters, setFilters] = useState({
    searchTerm: '',
    minPrice: '',
    maxPrice: '',
    minBedrooms: '',
    maxBedrooms: '',
    suburb: '',
    listingType: ''
  });

  const { user, loading: authLoading } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    searchProperties();
  }, [currentPage]);

  const searchProperties = async () => {
    setLoading(true);
    setError('');
    
    try {
      const params = {
        ...filters,
        page: currentPage,
        pageSize: 10
      };

      // Remove empty filters
      Object.keys(params).forEach(key => {
        if (params[key] === '') {
          delete params[key];
        }
      });

      const response = await api.get('/properties', { params });
      setProperties(response.data.properties);
      setTotalPages(response.data.totalPages);
    } catch (err) {
      setError('Failed to load properties');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleFilterChange = (field, value) => {
    setFilters(prev => ({ ...prev, [field]: value }));
  };

  const handleSearch = () => {
    setCurrentPage(1);
    searchProperties();
  };

  const handleFavoriteToggle = async (propertyId) => {
    // Check if auth is still loading
    if (authLoading) {
      console.log('Authentication still loading, please wait...');
      return;
    }
    
    if (!user) {
      navigate('/login', { state: { from: { pathname: '/' } } });
      return;
    }

    try {
      // Optimistically update the UI first
      setProperties(prevProperties => 
        prevProperties.map(property => 
          property.id === propertyId 
            ? { ...property, isFavorite: !property.isFavorite }
            : property
        )
      );

      // Then make the API call
      await api.post(`/favorites/${propertyId}`);
      
      // Only refresh if there's an error, otherwise trust the optimistic update
    } catch (err) {
      console.error('Failed to toggle favorite:', err);
      
      // Revert the optimistic update on error
      setProperties(prevProperties => 
        prevProperties.map(property => 
          property.id === propertyId 
            ? { ...property, isFavorite: !property.isFavorite }
            : property
        )
      );
      
      // Handle authentication errors specifically
      if (err.response?.status === 401) {
        navigate('/login', { state: { from: { pathname: '/' } } });
      } else {
        setError('Failed to save property. Please try again.');
      }
    }
  };

  const handlePropertyClick = (propertyId) => {
    navigate(`/property/${propertyId}`);
  };

  if (loading && properties.length === 0) {
    return (
      <Container sx={{ mt: 4, textAlign: 'center' }}>
        <CircularProgress />
      </Container>
    );
  }

  return (
    <Container maxWidth="lg" sx={{ mt: 4, mb: 4 }}>
      {/* Search Filters */}
      <Card sx={{ mb: 4, p: 3 }}>
        <Typography variant="h5" gutterBottom>
          Search Properties
        </Typography>
        <Grid container spacing={2} alignItems="center">
          <Grid item xs={12} sm={6} md={3}>
            <TextField
              fullWidth
              label="Search"
              value={filters.searchTerm}
              onChange={(e) => handleFilterChange('searchTerm', e.target.value)}
              placeholder="Title, description, suburb..."
            />
          </Grid>
          <Grid item xs={12} sm={6} md={2}>
            <TextField
              fullWidth
              label="Min Price"
              type="number"
              value={filters.minPrice}
              onChange={(e) => handleFilterChange('minPrice', e.target.value)}
            />
          </Grid>
          <Grid item xs={12} sm={6} md={2}>
            <TextField
              fullWidth
              label="Max Price"
              type="number"
              value={filters.maxPrice}
              onChange={(e) => handleFilterChange('maxPrice', e.target.value)}
            />
          </Grid>
          <Grid item xs={12} sm={6} md={2}>
            <FormControl fullWidth>
              <InputLabel>Listing Type</InputLabel>
              <Select
                value={filters.listingType}
                label="Listing Type"
                onChange={(e) => handleFilterChange('listingType', e.target.value)}
              >
                <MenuItem value="">All</MenuItem>
                <MenuItem value="Sale">Sale</MenuItem>
                <MenuItem value="Rent">Rent</MenuItem>
              </Select>
            </FormControl>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Button
              fullWidth
              variant="contained"
              onClick={handleSearch}
              sx={{ height: 56 }}
            >
              Search
            </Button>
          </Grid>
        </Grid>
      </Card>

      {/* Error Alert */}
      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      {/* Properties Grid */}
      <Grid container spacing={3}>
        {properties.map((property) => (
          <Grid item xs={12} sm={6} md={4} key={property.id}>
            <Card 
              sx={{ 
                height: '100%', 
                display: 'flex', 
                flexDirection: 'column',
                cursor: 'pointer',
                '&:hover': { boxShadow: 6 }
              }}
              onClick={() => handlePropertyClick(property.id)}
            >
              <CardMedia
                component="img"
                height="200"
                image={property.imageUrls?.[0] || 'https://via.placeholder.com/400x200?text=No+Image'}
                alt={property.title}
              />
              <CardContent sx={{ flexGrow: 1 }}>
                <Typography variant="h6" gutterBottom>
                  {property.title}
                </Typography>
                <Typography variant="body2" color="text.secondary" gutterBottom>
                  {property.address}, {property.suburb}
                </Typography>
                <Typography variant="h6" color="primary" gutterBottom>
                  ${property.price.toLocaleString()}
                  {property.listingType === 'Rent' && '/week'}
                </Typography>
                <Box sx={{ display: 'flex', gap: 1, mb: 2 }}>
                  <Chip label={`${property.bedrooms} beds`} size="small" />
                  <Chip label={`${property.bathrooms} baths`} size="small" />
                  <Chip label={`${property.carSpots} cars`} size="small" />
                  <Chip 
                    label={property.listingType} 
                    size="small" 
                    color={property.listingType === 'Sale' ? 'primary' : 'secondary'}
                  />
                </Box>
                <Button
                  variant="outlined"
                  fullWidth
                  type="button"
                  onClick={(e) => {
                    e.preventDefault();
                    e.stopPropagation();
                    handleFavoriteToggle(property.id);
                  }}
                  startIcon={property.isFavorite ? <FavoriteIcon color="error" /> : <FavoriteBorderIcon />}
                >
                  {property.isFavorite ? 'Saved' : 'Save'}
                </Button>
              </CardContent>
            </Card>
          </Grid>
        ))}
      </Grid>

      {/* Pagination */}
      {totalPages > 1 && (
        <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
          <Pagination
            count={totalPages}
            page={currentPage}
            onChange={(e, page) => setCurrentPage(page)}
            color="primary"
          />
        </Box>
      )}

      {!loading && properties.length === 0 && (
        <Box sx={{ textAlign: 'center', mt: 4 }}>
          <Typography variant="h6" color="text.secondary">
            No properties found matching your criteria
          </Typography>
        </Box>
      )}
    </Container>
  );
};

export default Home;
