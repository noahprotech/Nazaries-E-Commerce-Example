import axios from 'axios';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'https://localhost:7001/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request interceptor to add auth token
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('nazaries-token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor for error handling
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Handle unauthorized access
      localStorage.removeItem('nazaries-token');
      localStorage.removeItem('nazaries-user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Products API
export const productsApi = {
  getProducts: (params = {}) => api.get('/products', { params }),
  getProduct: (id) => api.get(`/products/${id}`),
  getProductBySku: (sku) => api.get(`/products/sku/${sku}`),
  getFeaturedProducts: (count = 8) => api.get(`/products/featured?count=${count}`),
  getRelatedProducts: (id, count = 5) => api.get(`/products/${id}/related?count=${count}`),
  getCategories: () => api.get('/products/categories'),
  searchProducts: (query, params = {}) => api.get('/products/search', { 
    params: { query, ...params } 
  }),
};

// Orders API
export const ordersApi = {
  getOrders: (params = {}) => api.get('/orders', { params }),
  getOrder: (id) => api.get(`/orders/${id}`),
  getOrderByNumber: (orderNumber) => api.get(`/orders/number/${orderNumber}`),
  createOrder: (orderData) => api.post('/orders', orderData),
  updateOrderStatus: (id, status) => api.put(`/orders/${id}/status`, { status }),
  cancelOrder: (id) => api.put(`/orders/${id}/cancel`),
  getOrdersByStatus: (status, params = {}) => api.get(`/orders/status/${status}`, { params }),
  processPayment: (orderId, paymentData) => api.post(`/orders/${orderId}/payment`, paymentData),
  getOrderPayments: (orderId) => api.get(`/orders/${orderId}/payments`),
};

// Personalization API
export const personalizationApi = {
  getPersonalizedProducts: (count = 10) => api.get(`/personalization/products?count=${count}`),
  getRecommendedProducts: (productId, count = 5) => api.get(`/personalization/recommendations/${productId}?count=${count}`),
  getTrendingProducts: (count = 8) => api.get(`/personalization/trending?count=${count}`),
  getRecentlyViewed: (count = 5) => api.get(`/personalization/recently-viewed?count=${count}`),
  getUserPreferences: () => api.get('/personalization/preferences'),
  updateUserPreferences: (key, value) => api.post('/personalization/preferences', { key, value }),
  trackProductView: (productId) => api.post('/personalization/track/view', { productId }),
  trackProductPurchase: (productId, quantity) => api.post('/personalization/track/purchase', { productId, quantity }),
  getCampaignProducts: (campaignId, count = 10) => api.get(`/personalization/campaigns/${campaignId}?count=${count}`),
};

// Auth API
export const authApi = {
  login: (credentials) => api.post('/auth/login', credentials),
  register: (userData) => api.post('/auth/register', userData),
  logout: () => api.post('/auth/logout'),
  refreshToken: () => api.post('/auth/refresh'),
  getProfile: () => api.get('/auth/profile'),
  updateProfile: (userData) => api.put('/auth/profile', userData),
  changePassword: (passwordData) => api.put('/auth/change-password', passwordData),
};

// Convenience methods for common operations
export const api = {
  // Products
  getProducts: (page = 1, pageSize = 20, category = null, search = null) => 
    productsApi.getProducts({ page, pageSize, category, search }),
  
  getProduct: (id) => productsApi.getProduct(id),
  
  getFeaturedProducts: (count = 8) => productsApi.getFeaturedProducts(count),
  
  getTrendingProducts: (count = 8) => personalizationApi.getTrendingProducts(count),
  
  searchProducts: (query, page = 1, pageSize = 20) => 
    productsApi.searchProducts(query, { page, pageSize }),
  
  getCategories: () => productsApi.getCategories(),
  
  // Orders
  getOrders: (page = 1, pageSize = 20) => ordersApi.getOrders({ page, pageSize }),
  
  createOrder: (orderData) => ordersApi.createOrder(orderData),
  
  processPayment: (orderId, paymentData) => ordersApi.processPayment(orderId, paymentData),
  
  // Personalization
  getPersonalizedProducts: (count = 10) => personalizationApi.getPersonalizedProducts(count),
  
  getRecommendedProducts: (productId, count = 5) => personalizationApi.getRecommendedProducts(productId, count),
  
  trackProductView: (productId) => personalizationApi.trackProductView(productId),
  
  trackProductPurchase: (productId, quantity) => personalizationApi.trackProductPurchase(productId, quantity),
  
  // Auth
  login: (email, password) => authApi.login({ email, password }),
  
  register: (userData) => authApi.register(userData),
  
  logout: () => authApi.logout(),
  
  getProfile: () => authApi.getProfile(),
  
  updateProfile: (userData) => authApi.updateProfile(userData),
};

export default api;
