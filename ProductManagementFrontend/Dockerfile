# Dockerfile for React Frontend
# This file defines how to build the frontend container image

# Stage 1: Build the React application
# Use Node.js 18 as the base image for building
FROM node:18-alpine AS build

# Set the working directory inside the container
WORKDIR /app

# Copy package.json and package-lock.json first
# This allows Docker to cache the npm install step if only source code changes
COPY package*.json ./

# Install dependencies
# This installs all the packages specified in package.json
RUN npm ci --only=production

# Copy the rest of the source code
COPY . .

# Build the application for production
# This creates optimized static files in the dist directory
RUN npm run build

# Stage 2: Serve the application with Nginx
# Use the official Nginx image for serving static files
FROM nginx:alpine

# Copy the built application from the build stage
COPY --from=build /app/dist /usr/share/nginx/html

# Copy custom Nginx configuration
# This configuration handles client-side routing
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Expose port 80
# This tells Docker that the container listens on port 80
EXPOSE 80

# Start Nginx
# This command runs when the container starts
CMD ["nginx", "-g", "daemon off;"]
