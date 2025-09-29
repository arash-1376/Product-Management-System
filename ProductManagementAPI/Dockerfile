# Dockerfile for .NET Core Web API
# This file defines how to build the API container image

# Use the official .NET 8.0 SDK image as the base image
# This image contains the .NET SDK needed to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set the working directory inside the container
WORKDIR /src

# Copy the project file first (for better Docker layer caching)
# This allows Docker to cache the restore step if only source code changes
COPY ProductManagementAPI.csproj .

# Restore the NuGet packages
# This downloads all the dependencies specified in the project file
RUN dotnet restore

# Copy the rest of the source code
COPY . .

# Build the application
# This compiles the C# code and creates the executable
RUN dotnet build -c Release -o /app/build

# Publish the application
# This creates a self-contained deployment
RUN dotnet publish -c Release -o /app/publish

# Use the official .NET 8.0 runtime image for the final stage
# This image is smaller and only contains the runtime, not the SDK
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Set the working directory inside the container
WORKDIR /app

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Create a directory for file uploads
RUN mkdir -p /app/uploads

# Expose port 80
# This tells Docker that the container listens on port 80
EXPOSE 80

# Set the entry point
# This command runs when the container starts
ENTRYPOINT ["dotnet", "ProductManagementAPI.dll"]
