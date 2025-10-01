# Product Management System

A web application for managing products, brands, and collections with .NET Core Web API backend and React TypeScript frontend.

## Features

- Product CRUD operations (Create, Read, Update, Delete)
- Brand and Collection management
- Excel import/update functionality
- SQLite database

## How to Run Locally

### 1. Start the Backend API

```powershell
cd ProductManagementAPI
dotnet run
```

The API will start on `http://localhost:5263`

### 2. Start the Frontend (in a new terminal)

```powershell
cd ProductManagementFrontend
npm start
```

The frontend will start on `http://localhost:3000`

### 3. Access the Application

Open your browser and go to `http://localhost:3000`

## Excel Import Format

The Excel file should have these columns:

- **Column A**: Product Code
- **Column B**: Description
- **Column C**: Extended Description (optional)
- **Column D**: Brand Code (optional)
- **Column E**: Collection Code (optional)

## API Endpoints

### Products
- `GET /api/products` - Get all products
- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Brands
- `GET /api/brands` - Get all brands
- `POST /api/brands` - Create brand

### Collections
- `GET /api/collections` - Get all collections
- `POST /api/collections` - Create collection

### Import
- `POST /api/import/products` - Import new products from Excel
- `POST /api/import/update-products` - Update existing products from Excel

## Tech Stack

- **Backend**: .NET Core 8.0, Entity Framework Core, SQLite
- **Frontend**: React 18, TypeScript, Axios, Webpack
- **Libraries**: ClosedXML (Excel processing)
