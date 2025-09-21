import React from 'react';
import { Link } from 'react-router-dom';
import styled from 'styled-components';
import { Facebook, Twitter, Instagram, Mail, Phone, MapPin } from 'lucide-react';

const FooterContainer = styled.footer`
  background-color: #1f2937;
  color: white;
  padding: 60px 0 20px;
  margin-top: 80px;
`;

const FooterContent = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
`;

const FooterGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 40px;
  margin-bottom: 40px;
`;

const FooterSection = styled.div`
  h3 {
    font-size: 18px;
    font-weight: 600;
    margin-bottom: 20px;
    color: #f9fafb;
  }
  
  p {
    color: #d1d5db;
    line-height: 1.6;
    margin-bottom: 16px;
  }
`;

const FooterLink = styled(Link)`
  color: #d1d5db;
  text-decoration: none;
  display: block;
  margin-bottom: 12px;
  transition: color 0.2s ease;
  
  &:hover {
    color: #60a5fa;
  }
`;

const ContactInfo = styled.div`
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 12px;
  color: #d1d5db;
  
  svg {
    width: 16px;
    height: 16px;
    flex-shrink: 0;
  }
`;

const SocialLinks = styled.div`
  display: flex;
  gap: 16px;
  margin-top: 20px;
`;

const SocialLink = styled.a`
  display: flex;
  align-items: center;
  justify-content: center;
  width: 40px;
  height: 40px;
  background-color: #374151;
  border-radius: 50%;
  color: white;
  text-decoration: none;
  transition: all 0.2s ease;
  
  &:hover {
    background-color: #2563eb;
    transform: translateY(-2px);
  }
`;

const FooterBottom = styled.div`
  border-top: 1px solid #374151;
  padding-top: 20px;
  text-align: center;
  color: #9ca3af;
`;

const NewsletterForm = styled.form`
  display: flex;
  gap: 12px;
  margin-top: 16px;
  
  @media (max-width: 480px) {
    flex-direction: column;
  }
`;

const NewsletterInput = styled.input`
  flex: 1;
  padding: 12px 16px;
  border: 1px solid #374151;
  border-radius: 6px;
  background-color: #374151;
  color: white;
  font-size: 14px;
  
  &::placeholder {
    color: #9ca3af;
  }
  
  &:focus {
    outline: none;
    border-color: #60a5fa;
  }
`;

const NewsletterButton = styled.button`
  padding: 12px 24px;
  background-color: #2563eb;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 500;
  cursor: pointer;
  transition: background-color 0.2s ease;
  
  &:hover {
    background-color: #1d4ed8;
  }
`;

function Footer() {
  return (
    <FooterContainer>
      <FooterContent>
        <FooterGrid>
          <FooterSection>
            <h3>Nazaríes</h3>
            <p>
              Your premier destination for quality products and exceptional service. 
              We're committed to providing the best shopping experience with a 
              curated selection of premium items.
            </p>
            <SocialLinks>
              <SocialLink href="#" aria-label="Facebook">
                <Facebook size={20} />
              </SocialLink>
              <SocialLink href="#" aria-label="Twitter">
                <Twitter size={20} />
              </SocialLink>
              <SocialLink href="#" aria-label="Instagram">
                <Instagram size={20} />
              </SocialLink>
            </SocialLinks>
          </FooterSection>

          <FooterSection>
            <h3>Quick Links</h3>
            <FooterLink to="/">Home</FooterLink>
            <FooterLink to="/products">Products</FooterLink>
            <FooterLink to="/about">About Us</FooterLink>
            <FooterLink to="/contact">Contact</FooterLink>
            <FooterLink to="/faq">FAQ</FooterLink>
            <FooterLink to="/shipping">Shipping Info</FooterLink>
            <FooterLink to="/returns">Returns</FooterLink>
          </FooterSection>

          <FooterSection>
            <h3>Customer Service</h3>
            <FooterLink to="/support">Support Center</FooterLink>
            <FooterLink to="/track-order">Track Your Order</FooterLink>
            <FooterLink to="/size-guide">Size Guide</FooterLink>
            <FooterLink to="/gift-cards">Gift Cards</FooterLink>
            <FooterLink to="/wishlist">Wishlist</FooterLink>
            <FooterLink to="/account">My Account</FooterLink>
          </FooterSection>

          <FooterSection>
            <h3>Contact Info</h3>
            <ContactInfo>
              <MapPin size={16} />
              <span>123 Commerce Street, Business District, City 12345</span>
            </ContactInfo>
            <ContactInfo>
              <Phone size={16} />
              <span>+1 (555) 123-4567</span>
            </ContactInfo>
            <ContactInfo>
              <Mail size={16} />
              <span>info@nazaries.com</span>
            </ContactInfo>
            
            <h4 style={{ marginTop: '24px', marginBottom: '12px', fontSize: '16px' }}>
              Newsletter
            </h4>
            <p style={{ fontSize: '14px' }}>
              Subscribe to get updates on new products and exclusive offers.
            </p>
            <NewsletterForm>
              <NewsletterInput
                type="email"
                placeholder="Enter your email"
                required
              />
              <NewsletterButton type="submit">
                Subscribe
              </NewsletterButton>
            </NewsletterForm>
          </FooterSection>
        </FooterGrid>

        <FooterBottom>
          <p>&copy; 2024 Nazaríes. All rights reserved. | Privacy Policy | Terms of Service</p>
        </FooterBottom>
      </FooterContent>
    </FooterContainer>
  );
}

export default Footer;
