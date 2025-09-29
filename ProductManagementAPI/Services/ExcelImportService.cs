using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Services
{
    /// <summary>
    /// ExcelImportService handles importing products from Excel files
    /// This service can both create new products and update existing ones
    /// </summary>
    public class ExcelImportService : IExcelImportService
    {
        // Private field to hold the database context
        private readonly ProductDbContext _context;

        /// <summary>
        /// Constructor that receives the database context through dependency injection
        /// </summary>
        /// <param name="context">The database context for accessing data</param>
        public ExcelImportService(ProductDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Imports new products from an Excel file
        /// </summary>
        /// <param name="filePath">Path to the Excel file to import</param>
        /// <returns>Number of products imported</returns>
        public async Task<int> ImportProductsAsync(string filePath)
        {
            // Counter to track how many products were imported
            int importedCount = 0;

            // Create a new file path with .xlsx extension
            var newFilePath = Path.ChangeExtension(filePath, ".xlsx");
            
            // Copy the file to the new path with correct extension
            System.IO.File.Copy(filePath, newFilePath, true);

            // Open the Excel file using ClosedXML
            using (var workbook = new XLWorkbook(newFilePath))
            {
                // Get the first worksheet (sheet) in the Excel file
                var worksheet = workbook.Worksheets.First();

                // Get the number of rows with data (skip header row)
                int rowCount = worksheet.RowsUsed().Count();

                // Loop through each row starting from row 2 (skip header row 1)
                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        // Read data from Excel columns
                        string code = worksheet.Cell(row, 1).GetString().Trim();
                        string description = worksheet.Cell(row, 2).GetString().Trim();
                        string extendedDescription = worksheet.Cell(row, 3).GetString().Trim();
                        string brand = worksheet.Cell(row, 4).GetString().Trim();
                        string collection = worksheet.Cell(row, 5).GetString().Trim();

                        // Create a new product object
                        var product = new Product
                        {
                            Code = code,
                            Description = description,
                            ExtendedDescription = extendedDescription,
                            TSINS = DateTime.UtcNow
                        };

                        // Handle Brand
                        if (!string.IsNullOrEmpty(brand))
                        {
                            // Check if brand already exists
                            var existingBrand = await _context.Brands.FirstOrDefaultAsync(b => b.Code == brand);
                            if (existingBrand == null)
                            {
                                // Create new brand
                                existingBrand = new Brand
                                {
                                    Code = brand,
                                    Description = brand
                                };
                                _context.Brands.Add(existingBrand);
                                await _context.SaveChangesAsync(); // Save to get the ID
                            }
                            product.FIDBrand = existingBrand.ID;
                        }

                        // Handle Collection
                        if (!string.IsNullOrEmpty(collection))
                        {
                            // Check if collection already exists
                            var existingCollection = await _context.Collections.FirstOrDefaultAsync(c => c.Code == collection);
                            if (existingCollection == null)
                            {
                                // Create new collection
                                existingCollection = new Collection
                                {
                                    Code = collection,
                                    Description = collection,
                                    FIDBrand = product.FIDBrand ?? 1 // Default to first brand if no brand specified
                                };
                                _context.Collections.Add(existingCollection);
                                await _context.SaveChangesAsync(); // Save to get the ID
                            }
                            product.FIDCollection = existingCollection.ID;
                        }

                        // Check if the product code is not empty
                        if (!string.IsNullOrEmpty(product.Code))
                        {
                            // Check if a product with this code already exists
                            var existingProduct = await _context.Products
                                .FirstOrDefaultAsync(p => p.Code == product.Code);

                            // Only add if the product doesn't already exist
                            if (existingProduct == null)
                            {
                                // Add the product to the database context
                                _context.Products.Add(product);
                                importedCount++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error and continue with the next row
                        // In a real application, you might want to log this to a file or database
                        Console.WriteLine($"Error importing row {row}: {ex.Message}");
                    }
                }

                // Save all changes to the database
                await _context.SaveChangesAsync();
            }

            // Clean up the temporary file
            if (System.IO.File.Exists(newFilePath))
            {
                System.IO.File.Delete(newFilePath);
            }

            // Return the number of products imported
            return importedCount;
        }

        /// <summary>
        /// Updates existing products from an Excel file
        /// </summary>
        /// <param name="filePath">Path to the Excel file to import</param>
        /// <returns>Number of products updated</returns>
        public async Task<int> UpdateProductsAsync(string filePath)
        {
            // Counter to track how many products were updated
            int updatedCount = 0;

            // Create a new file path with .xlsx extension
            var newFilePath = Path.ChangeExtension(filePath, ".xlsx");
            
            // Copy the file to the new path with correct extension
            System.IO.File.Copy(filePath, newFilePath, true);

            // Open the Excel file using ClosedXML
            using (var workbook = new XLWorkbook(newFilePath))
            {
                // Get the first worksheet (sheet) in the Excel file
                var worksheet = workbook.Worksheets.First();

                // Get the number of rows with data (skip header row)
                int rowCount = worksheet.RowsUsed().Count();

                // Loop through each row starting from row 2 (skip header row 1)
                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        // Read data from Excel columns
                        string productCode = worksheet.Cell(row, 1).GetString().Trim();
                        string description = worksheet.Cell(row, 2).GetString().Trim();
                        string extendedDescription = worksheet.Cell(row, 3).GetString().Trim();
                        string brand = worksheet.Cell(row, 4).GetString().Trim();
                        string collection = worksheet.Cell(row, 5).GetString().Trim();

                        // Check if the product code is not empty
                        if (!string.IsNullOrEmpty(productCode))
                        {
                            // Find the existing product by code
                            var existingProduct = await _context.Products
                                .FirstOrDefaultAsync(p => p.Code == productCode);

                            // If the product exists, update it
                            if (existingProduct != null)
                            {
                                // Update basic product information
                                existingProduct.Description = description;
                                existingProduct.ExtendedDescription = extendedDescription;

                                // Handle Brand
                                if (!string.IsNullOrEmpty(brand))
                                {
                                    // Check if brand already exists
                                    var existingBrand = await _context.Brands.FirstOrDefaultAsync(b => b.Code == brand);
                                    if (existingBrand == null)
                                    {
                                        // Create new brand
                                        existingBrand = new Brand
                                        {
                                            Code = brand,
                                            Description = brand
                                        };
                                        _context.Brands.Add(existingBrand);
                                        await _context.SaveChangesAsync(); // Save to get the ID
                                    }
                                    existingProduct.FIDBrand = existingBrand.ID;
                                }

                                // Handle Collection
                                if (!string.IsNullOrEmpty(collection))
                                {
                                    // Check if collection already exists
                                    var existingCollection = await _context.Collections.FirstOrDefaultAsync(c => c.Code == collection);
                                    if (existingCollection == null)
                                    {
                                        // Create new collection
                                        existingCollection = new Collection
                                        {
                                            Code = collection,
                                            Description = collection,
                                            FIDBrand = existingProduct.FIDBrand ?? 1 // Default to first brand if no brand specified
                                        };
                                        _context.Collections.Add(existingCollection);
                                        await _context.SaveChangesAsync(); // Save to get the ID
                                    }
                                    existingProduct.FIDCollection = existingCollection.ID;
                                }

                                // Mark the entity as modified so Entity Framework knows to update it
                                _context.Entry(existingProduct).State = EntityState.Modified;
                                updatedCount++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error and continue with the next row
                        Console.WriteLine($"Error updating row {row}: {ex.Message}");
                    }
                }

                // Save all changes to the database
                await _context.SaveChangesAsync();
            }

            // Clean up the temporary file
            if (System.IO.File.Exists(newFilePath))
            {
                System.IO.File.Delete(newFilePath);
            }

            // Return the number of products updated
            return updatedCount;
        }
    }
}
