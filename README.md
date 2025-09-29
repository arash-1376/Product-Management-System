# Product Management System

A complete web application for managing products with .NET Core Web API backend and React TypeScript frontend.

## Features

- **Product Management**: Create, read, update, and delete products
- **Excel Import**: Import products from Excel files (.xlsx, .xls)
- **Database**: SQL Server with Entity Framework Code First
- **Modern UI**: React with TypeScript and responsive design
- **Docker Support**: Complete containerization with docker-compose

## Architecture

- **Backend**: .NET Core 8.0 Web API
- **Frontend**: React 18 with TypeScript
- **Database**: SQL Server 2022
- **ORM**: Entity Framework Core
- **File Processing**: ClosedXML for Excel files
- **Containerization**: Docker & Docker Compose

## Database Schema

The system uses the following entities:
- **Product**: Main product entity with code, description, and timestamps
- **Brand**: Product brands
- **Collection**: Product collections within brands
- **File**: File storage for product attachments
- **ProductFile**: Junction table for product-file relationships

## Prerequisites

- Docker and Docker Compose
- .NET 8.0 SDK (for local development)
- Node.js 18+ (for local development)

## Quick Start with Docker

1. **Clone or download the project files**

2. **Update the database password** in `docker-compose.yml`:
   ```yaml
   SA_PASSWORD: "YourStrong@Passw0rd"
   ```

3. **Start the application**:
   ```bash
   docker-compose up -d
   ```

4. **Access the application**:
   - Frontend: http://localhost:3000
   - API: http://localhost:5000
   - API Documentation: http://localhost:5000/swagger

## Local Development

### Backend (API)

1. **Navigate to the API directory**:
   ```bash
   cd ProductManagementAPI
   ```

2. **Restore packages**:
   ```bash
   dotnet restore
   ```

3. **Update connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"
   }
   ```

4. **Run the API**:
   ```bash
   dotnet run
   ```

### Frontend

1. **Navigate to the frontend directory**:
   ```bash
   cd ProductManagementFrontend
   ```

2. **Install dependencies**:
   ```bash
   npm install
   ```

3. **Update API URL** in `src/App.tsx`:
   ```typescript
   const API_BASE_URL = 'https://localhost:7000/api';
   ```

4. **Start the development server**:
   ```bash
   npm start
   ```

## API Endpoints

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Import
- `POST /api/import/products` - Import new products from Excel
- `POST /api/import/update-products` - Update existing products from Excel

## Excel Import Format

The Excel file should have the following columns:
- **Column A**: Product Code (required)
- **Column B**: Product Description (required)
- **Column C**: Extended Description (optional)

## File Structure

```
├── ProductManagementAPI/          # .NET Core Web API
│   ├── Controllers/               # API controllers
│   ├── Data/                      # Database context
│   ├── Models/                    # Entity models
│   ├── Services/                  # Business logic services
│   └── Dockerfile                 # API container definition
├── ProductManagementFrontend/     # React TypeScript app
│   ├── src/                       # Source code
│   ├── public/                    # Static files
│   └── Dockerfile                 # Frontend container definition
├── docker-compose.yml             # Multi-container setup
└── README.md                      # This file
```

## Docker Services

- **sqlserver**: SQL Server 2022 database
- **api**: .NET Core Web API
- **frontend**: React application served by Nginx

## Configuration

### Environment Variables

- `SA_PASSWORD`: SQL Server administrator password
- `ConnectionStrings__DefaultConnection`: Database connection string
- `ASPNETCORE_ENVIRONMENT`: ASP.NET Core environment

### Ports

- **Frontend**: 3000
- **API**: 5000
- **Database**: 1433

## Troubleshooting

### Common Issues

1. **Database connection fails**:
   - Check if SQL Server container is running
   - Verify connection string in docker-compose.yml
   - Ensure password meets SQL Server requirements

2. **Frontend can't connect to API**:
   - Check if API container is running
   - Verify CORS configuration
   - Check API URL in frontend code

3. **Excel import fails**:
   - Ensure file format is .xlsx or .xls
   - Check column headers match expected format
   - Verify file permissions

### Logs

View container logs:
```bash
docker-compose logs [service-name]
```

## Development Notes

- The application uses Entity Framework Code First approach
- Database is automatically created on first run
- CORS is configured to allow frontend-backend communication
- File uploads are handled with proper validation
- All code includes detailed comments for beginners

## Security Considerations

- Change default database password in production
- Use HTTPS in production
- Implement proper authentication/authorization
- Validate all file uploads
- Use environment variables for sensitive configuration

## License

This project is created for educational purposes.
