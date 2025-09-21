import React from 'react';
import { Link } from 'react-router-dom';
import styled from 'styled-components';
import { useQuery } from 'react-query';
import { motion } from 'framer-motion';
import { ArrowRight, Star, Truck, Shield, RotateCcw } from 'lucide-react';
import ProductCard from '../components/ProductCard';
import Hero from '../components/Hero';
import { api } from '../services/api';

const HomeContainer = styled.div`
  min-height: 100vh;
`;

const Section = styled.section`
  padding: 80px 0;
  
  &:nth-child(even) {
    background-color: #f8fafc;
  }
`;

const Container = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
`;

const SectionTitle = styled.h2`
  font-size: 32px;
  font-weight: 700;
  text-align: center;
  margin-bottom: 16px;
  color: #1f2937;
`;

const SectionSubtitle = styled.p`
  font-size: 18px;
  color: #6b7280;
  text-align: center;
  margin-bottom: 60px;
  max-width: 600px;
  margin-left: auto;
  margin-right: auto;
`;

const ProductsGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
  gap: 30px;
  margin-bottom: 40px;
`;

const ViewAllButton = styled(Link)`
  display: inline-flex;
  align-items: center;
  gap: 8px;
  background-color: #2563eb;
  color: white;
  padding: 12px 24px;
  border-radius: 8px;
  text-decoration: none;
  font-weight: 500;
  transition: all 0.2s ease;
  margin: 0 auto;
  
  &:hover {
    background-color: #1d4ed8;
    transform: translateY(-2px);
  }
`;

const FeaturesGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 40px;
  margin-top: 60px;
`;

const FeatureCard = styled(motion.div)`
  text-align: center;
  padding: 40px 20px;
  background: white;
  border-radius: 12px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
  transition: all 0.3s ease;
  
  &:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.1);
  }
`;

const FeatureIcon = styled.div`
  width: 80px;
  height: 80px;
  background: linear-gradient(135deg, #2563eb, #1d4ed8);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto 24px;
  color: white;
`;

const FeatureTitle = styled.h3`
  font-size: 20px;
  font-weight: 600;
  margin-bottom: 12px;
  color: #1f2937;
`;

const FeatureDescription = styled.p`
  color: #6b7280;
  line-height: 1.6;
`;

const StatsGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 40px;
  margin-top: 60px;
`;

const StatCard = styled.div`
  text-align: center;
  padding: 30px 20px;
`;

const StatNumber = styled.div`
  font-size: 48px;
  font-weight: 700;
  color: #2563eb;
  margin-bottom: 8px;
`;

const StatLabel = styled.div`
  font-size: 16px;
  color: #6b7280;
  font-weight: 500;
`;

const LoadingSpinner = styled.div`
  display: flex;
  justify-content: center;
  align-items: center;
  height: 200px;
`;

const Spinner = styled.div`
  width: 40px;
  height: 40px;
  border: 4px solid #f3f4f6;
  border-top: 4px solid #2563eb;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  
  @keyframes spin {
    0% { transform: rotate(0deg); }
    100% { transform: rotate(360deg); }
  }
`;

function Home() {
  const { data: featuredProducts, isLoading: isLoadingFeatured } = useQuery(
    'featured-products',
    () => api.getFeaturedProducts(8),
    {
      staleTime: 5 * 60 * 1000, // 5 minutes
    }
  );

  const { data: trendingProducts, isLoading: isLoadingTrending } = useQuery(
    'trending-products',
    () => api.getTrendingProducts(4),
    {
      staleTime: 5 * 60 * 1000,
    }
  );

  const features = [
    {
      icon: <Truck size={32} />,
      title: 'Free Shipping',
      description: 'Free shipping on orders over $100. Fast and reliable delivery to your doorstep.'
    },
    {
      icon: <Shield size={32} />,
      title: 'Secure Payment',
      description: 'Your payment information is safe and secure with our encrypted checkout process.'
    },
    {
      icon: <RotateCcw size={32} />,
      title: 'Easy Returns',
      description: '30-day return policy. If you\'re not satisfied, we\'ll make it right.'
    },
    {
      icon: <Star size={32} />,
      title: 'Quality Guarantee',
      description: 'We only sell high-quality products from trusted brands and suppliers.'
    }
  ];

  const stats = [
    { number: '10K+', label: 'Happy Customers' },
    { number: '50K+', label: 'Products Sold' },
    { number: '99%', label: 'Customer Satisfaction' },
    { number: '24/7', label: 'Customer Support' }
  ];

  return (
    <HomeContainer>
      <Hero />
      
      <Section>
        <Container>
          <SectionTitle>Featured Products</SectionTitle>
          <SectionSubtitle>
            Discover our handpicked selection of premium products
          </SectionSubtitle>
          
          {isLoadingFeatured ? (
            <LoadingSpinner>
              <Spinner />
            </LoadingSpinner>
          ) : (
            <>
              <ProductsGrid>
                {featuredProducts?.map((product) => (
                  <ProductCard key={product.id} product={product} />
                ))}
              </ProductsGrid>
              <div style={{ textAlign: 'center' }}>
                <ViewAllButton to="/products">
                  View All Products
                  <ArrowRight size={20} />
                </ViewAllButton>
              </div>
            </>
          )}
        </Container>
      </Section>

      <Section>
        <Container>
          <SectionTitle>Why Choose Nazaríes?</SectionTitle>
          <SectionSubtitle>
            We're committed to providing the best shopping experience
          </SectionSubtitle>
          
          <FeaturesGrid>
            {features.map((feature, index) => (
              <FeatureCard
                key={index}
                initial={{ opacity: 0, y: 20 }}
                whileInView={{ opacity: 1, y: 0 }}
                transition={{ duration: 0.5, delay: index * 0.1 }}
                viewport={{ once: true }}
              >
                <FeatureIcon>
                  {feature.icon}
                </FeatureIcon>
                <FeatureTitle>{feature.title}</FeatureTitle>
                <FeatureDescription>{feature.description}</FeatureDescription>
              </FeatureCard>
            ))}
          </FeaturesGrid>
        </Container>
      </Section>

      <Section>
        <Container>
          <SectionTitle>Trending Now</SectionTitle>
          <SectionSubtitle>
            See what's popular with our customers
          </SectionSubtitle>
          
          {isLoadingTrending ? (
            <LoadingSpinner>
              <Spinner />
            </LoadingSpinner>
          ) : (
            <ProductsGrid>
              {trendingProducts?.map((product) => (
                <ProductCard key={product.id} product={product} />
              ))}
            </ProductsGrid>
          )}
        </Container>
      </Section>

      <Section>
        <Container>
          <SectionTitle>Our Impact</SectionTitle>
          <SectionSubtitle>
            Numbers that speak for themselves
          </SectionSubtitle>
          
          <StatsGrid>
            {stats.map((stat, index) => (
              <StatCard key={index}>
                <StatNumber>{stat.number}</StatNumber>
                <StatLabel>{stat.label}</StatLabel>
              </StatCard>
            ))}
          </StatsGrid>
        </Container>
      </Section>
    </HomeContainer>
  );
}

export default Home;
