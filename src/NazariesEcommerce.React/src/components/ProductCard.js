import React from 'react';
import { Link } from 'react-router-dom';
import styled from 'styled-components';
import { motion } from 'framer-motion';
import { Heart, ShoppingCart, Star, Eye } from 'lucide-react';
import { useCart } from '../context/CartContext';
import toast from 'react-hot-toast';

const CardContainer = styled(motion.div)`
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
  transition: all 0.3s ease;
  position: relative;
  
  &:hover {
    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.15);
    transform: translateY(-5px);
  }
`;

const ImageContainer = styled.div`
  position: relative;
  width: 100%;
  height: 250px;
  overflow: hidden;
  background-color: #f8fafc;
`;

const ProductImage = styled.img`
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 0.3s ease;
  
  ${CardContainer}:hover & {
    transform: scale(1.05);
  }
`;

const Badge = styled.div`
  position: absolute;
  top: 12px;
  left: 12px;
  background-color: ${props => props.color || '#ef4444'};
  color: white;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
`;

const ActionButtons = styled.div`
  position: absolute;
  top: 12px;
  right: 12px;
  display: flex;
  flex-direction: column;
  gap: 8px;
  opacity: 0;
  transform: translateX(10px);
  transition: all 0.3s ease;
  
  ${CardContainer}:hover & {
    opacity: 1;
    transform: translateX(0);
  }
`;

const ActionButton = styled.button`
  width: 36px;
  height: 36px;
  border: none;
  border-radius: 50%;
  background-color: white;
  color: #6b7280;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s ease;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  
  &:hover {
    background-color: #2563eb;
    color: white;
    transform: scale(1.1);
  }
`;

const CardContent = styled.div`
  padding: 20px;
`;

const Category = styled.div`
  font-size: 12px;
  color: #6b7280;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  margin-bottom: 8px;
`;

const ProductName = styled.h3`
  font-size: 16px;
  font-weight: 600;
  color: #1f2937;
  margin-bottom: 8px;
  line-height: 1.4;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
`;

const Rating = styled.div`
  display: flex;
  align-items: center;
  gap: 4px;
  margin-bottom: 12px;
`;

const Stars = styled.div`
  display: flex;
  gap: 2px;
`;

const StarIcon = styled(Star)`
  width: 14px;
  height: 14px;
  color: ${props => props.filled ? '#fbbf24' : '#d1d5db'};
  fill: ${props => props.filled ? '#fbbf24' : 'none'};
`;

const RatingText = styled.span`
  font-size: 12px;
  color: #6b7280;
  margin-left: 4px;
`;

const PriceContainer = styled.div`
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
`;

const Price = styled.div`
  display: flex;
  align-items: baseline;
  gap: 8px;
`;

const CurrentPrice = styled.span`
  font-size: 18px;
  font-weight: 700;
  color: #1f2937;
`;

const OriginalPrice = styled.span`
  font-size: 14px;
  color: #6b7280;
  text-decoration: line-through;
`;

const AddToCartButton = styled.button`
  width: 100%;
  padding: 12px;
  background-color: #2563eb;
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: 600;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.2s ease;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  
  &:hover {
    background-color: #1d4ed8;
    transform: translateY(-1px);
  }
  
  &:active {
    transform: translateY(0);
  }
`;

const StockStatus = styled.div`
  font-size: 12px;
  color: ${props => props.inStock ? '#059669' : '#dc2626'};
  margin-bottom: 8px;
  font-weight: 500;
`;

function ProductCard({ product }) {
  const { addToCart, isInCart } = useCart();
  const isInWishlist = false; // This would come from a wishlist context

  const handleAddToCart = (e) => {
    e.preventDefault();
    e.stopPropagation();
    
    if (product.stockQuantity > 0) {
      addToCart(product, 1);
      toast.success('Added to cart!');
    } else {
      toast.error('Product is out of stock');
    }
  };

  const handleWishlistToggle = (e) => {
    e.preventDefault();
    e.stopPropagation();
    // Wishlist functionality would be implemented here
    toast.success(isInWishlist ? 'Removed from wishlist' : 'Added to wishlist');
  };

  const handleQuickView = (e) => {
    e.preventDefault();
    e.stopPropagation();
    // Quick view functionality would be implemented here
  };

  const renderStars = (rating) => {
    const stars = [];
    const fullStars = Math.floor(rating);
    const hasHalfStar = rating % 1 !== 0;

    for (let i = 0; i < 5; i++) {
      if (i < fullStars) {
        stars.push(<StarIcon key={i} filled />);
      } else if (i === fullStars && hasHalfStar) {
        stars.push(<StarIcon key={i} filled style={{ opacity: 0.5 }} />);
      } else {
        stars.push(<StarIcon key={i} />);
      }
    }
    return stars;
  };

  const discountPercentage = product.compareAtPrice 
    ? Math.round(((product.compareAtPrice - product.price) / product.compareAtPrice) * 100)
    : 0;

  return (
    <CardContainer
      whileHover={{ scale: 1.02 }}
      whileTap={{ scale: 0.98 }}
    >
      <Link to={`/products/${product.id}`} style={{ textDecoration: 'none' }}>
        <ImageContainer>
          <ProductImage 
            src={product.imageUrl || 'https://via.placeholder.com/300x250?text=No+Image'} 
            alt={product.name}
            onError={(e) => {
              e.target.src = 'https://via.placeholder.com/300x250?text=No+Image';
            }}
          />
          
          {discountPercentage > 0 && (
            <Badge color="#ef4444">
              -{discountPercentage}%
            </Badge>
          )}
          
          {product.isFeatured && (
            <Badge color="#f59e0b">
              Featured
            </Badge>
          )}
          
          <ActionButtons>
            <ActionButton onClick={handleWishlistToggle}>
              <Heart size={16} fill={isInWishlist ? '#ef4444' : 'none'} color={isInWishlist ? '#ef4444' : '#6b7280'} />
            </ActionButton>
            <ActionButton onClick={handleQuickView}>
              <Eye size={16} />
            </ActionButton>
          </ActionButtons>
        </ImageContainer>
        
        <CardContent>
          <Category>{product.category?.name || 'Uncategorized'}</Category>
          
          <ProductName>{product.name}</ProductName>
          
          <Rating>
            <Stars>
              {renderStars(product.averageRating || 4.5)}
            </Stars>
            <RatingText>({product.reviewCount || 0})</RatingText>
          </Rating>
          
          <StockStatus inStock={product.stockQuantity > 0}>
            {product.stockQuantity > 0 
              ? `${product.stockQuantity} in stock` 
              : 'Out of stock'
            }
          </StockStatus>
          
          <PriceContainer>
            <Price>
              <CurrentPrice>${product.price.toFixed(2)}</CurrentPrice>
              {product.compareAtPrice && (
                <OriginalPrice>${product.compareAtPrice.toFixed(2)}</OriginalPrice>
              )}
            </Price>
          </PriceContainer>
          
          <AddToCartButton 
            onClick={handleAddToCart}
            disabled={product.stockQuantity === 0}
            style={{ 
              opacity: product.stockQuantity === 0 ? 0.5 : 1,
              cursor: product.stockQuantity === 0 ? 'not-allowed' : 'pointer'
            }}
          >
            <ShoppingCart size={16} />
            {isInCart(product.id) ? 'In Cart' : 'Add to Cart'}
          </AddToCartButton>
        </CardContent>
      </Link>
    </CardContainer>
  );
}

export default ProductCard;
