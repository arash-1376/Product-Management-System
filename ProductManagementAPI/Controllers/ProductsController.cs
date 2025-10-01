using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Controllers
{
    /// <summary>
    /// ProductsController handles all HTTP requests related to products
    /// This controller provides CRUD operations (Create, Read, Update, Delete) for products
    /// </summary>
    [ApiController] // This attribute marks this class as an API controller
    [Route("api/[controller]")] // This sets the base route to /api/products
    public class ProductsController : ControllerBase
    {
        // Private field to hold the database context
        // This allows us to interact with the database
        private readonly ProductDbContext _context;

        /// <summary>
        /// Constructor that receives the database context through dependency injection
        /// The framework automatically provides this when the controller is created
        /// </summary>
        /// <param name="context">The database context for accessing data</param>
        public ProductsController(ProductDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/products
        /// Retrieves all products from the database
        /// </summary>
        /// <returns>List of all products</returns>
        [HttpGet]
        public async Task<ActionResult> GetProducts()
        {
            // Query the database to get all products
            // Use anonymous type to avoid circular references completely
            var products = await _context.Products
                .Select(p => new
                {
                    ID = p.ID,
                    Code = p.Code,
                    Description = p.Description,
                    ExtendedDescription = p.ExtendedDescription,
                    TSINS = p.TSINS,
                    FIDBrand = p.FIDBrand,
                    FIDCollection = p.FIDCollection,
                    Brand = p.Brand != null ? new
                    {
                        ID = p.Brand.ID,
                        Code = p.Brand.Code,
                        Description = p.Brand.Description
                    } : null,
                    Collection = p.Collection != null ? new
                    {
                        ID = p.Collection.ID,
                        Code = p.Collection.Code,
                        Description = p.Collection.Description,
                        FIDBrand = p.Collection.FIDBrand
                    } : null
                })
                .ToListAsync();

            // Return the products with HTTP 200 OK status
            return Ok(products);
        }

        /// <summary>
        /// GET /api/products/{id}
        /// Retrieves a specific product by its ID
        /// </summary>
        /// <param name="id">The ID of the product to retrieve</param>
        /// <returns>The product if found, or 404 Not Found if not found</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            // Query the database to find a product with the specified ID
            // Include related data for complete information
            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Collection)
                .Include(p => p.ProductFiles)
                    .ThenInclude(pf => pf.File)
                .FirstOrDefaultAsync(p => p.ID == id);

            // If no product is found, return 404 Not Found
            if (product == null)
            {
                return NotFound();
            }

            // Return the product with HTTP 200 OK status
            return Ok(product);
        }

        /// <summary>
        /// POST /api/products
        /// Creates a new product in the database
        /// </summary>
        /// <param name="product">The product data to create</param>
        /// <returns>The created product with its assigned ID</returns>
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            // Set the creation timestamp
            product.TSINS = DateTime.UtcNow;

            // Validate foreign key references
            if (product.FIDBrand.HasValue)
            {
                var brandExists = await _context.Brands.AnyAsync(b => b.ID == product.FIDBrand.Value);
                if (!brandExists)
                {
                    return BadRequest($"Brand with ID {product.FIDBrand.Value} does not exist.");
                }
            }

            if (product.FIDCollection.HasValue)
            {
                var collectionExists = await _context.Collections.AnyAsync(c => c.ID == product.FIDCollection.Value);
                if (!collectionExists)
                {
                    return BadRequest($"Collection with ID {product.FIDCollection.Value} does not exist.");
                }
            }

            // Add the product to the database context
            _context.Products.Add(product);

            // Save the changes to the database
            await _context.SaveChangesAsync();

            // Return the created product with HTTP 201 Created status
            // The CreatedAtAction method also includes the location header
            return CreatedAtAction(nameof(GetProduct), new { id = product.ID }, product);
        }

        /// <summary>
        /// PUT /api/products/{id}
        /// Updates an existing product in the database
        /// </summary>
        /// <param name="id">The ID of the product to update</param>
        /// <param name="product">The updated product data</param>
        /// <returns>No content if successful, or 404 if product not found</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            // Check if the ID in the URL matches the ID in the product data
            if (id != product.ID)
            {
                return BadRequest("Product ID mismatch");
            }

            // Check if the product exists in the database
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Validate foreign key references
            if (product.FIDBrand.HasValue)
            {
                var brandExists = await _context.Brands.AnyAsync(b => b.ID == product.FIDBrand.Value);
                if (!brandExists)
                {
                    return BadRequest($"Brand with ID {product.FIDBrand.Value} does not exist.");
                }
            }

            if (product.FIDCollection.HasValue)
            {
                var collectionExists = await _context.Collections.AnyAsync(c => c.ID == product.FIDCollection.Value);
                if (!collectionExists)
                {
                    return BadRequest($"Collection with ID {product.FIDCollection.Value} does not exist.");
                }
            }

            // Update the existing product with the new data
            existingProduct.Code = product.Code;
            existingProduct.Description = product.Description;
            existingProduct.ExtendedDescription = product.ExtendedDescription;
            existingProduct.FIDBrand = product.FIDBrand;
            existingProduct.FIDCollection = product.FIDCollection;

            // Mark the entity as modified so Entity Framework knows to update it
            _context.Entry(existingProduct).State = EntityState.Modified;

            try
            {
                // Save the changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrency conflicts (when another user modifies the same record)
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Return HTTP 204 No Content to indicate successful update
            return NoContent();
        }

        /// <summary>
        /// DELETE /api/products/{id}
        /// Deletes a product from the database
        /// </summary>
        /// <param name="id">The ID of the product to delete</param>
        /// <returns>No content if successful, or 404 if product not found</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            // Find the product to delete
            var product = await _context.Products.FindAsync(id);
            
            // If product doesn't exist, return 404 Not Found
            if (product == null)
            {
                return NotFound();
            }

            // Remove the product from the database context
            _context.Products.Remove(product);

            // Save the changes to the database
            await _context.SaveChangesAsync();

            // Return HTTP 204 No Content to indicate successful deletion
            return NoContent();
        }

        /// <summary>
        /// Helper method to check if a product exists in the database
        /// </summary>
        /// <param name="id">The ID of the product to check</param>
        /// <returns>True if the product exists, false otherwise</returns>
        private bool ProductExists(int id)
        {
            // Query the database to check if a product with the given ID exists
            return _context.Products.Any(e => e.ID == id);
        }
    }
}
