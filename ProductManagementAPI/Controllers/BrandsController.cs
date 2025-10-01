using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Controllers
{
    /// <summary>
    /// BrandsController handles all HTTP requests related to brands
    /// This controller provides CRUD operations (Create, Read, Update, Delete) for brands
    /// </summary>
    [ApiController] // This attribute marks this class as an API controller
    [Route("api/[controller]")] // This sets the base route to /api/brands
    public class BrandsController : ControllerBase
    {
        // Private field to hold the database context
        // This allows us to interact with the database
        private readonly ProductDbContext _context;

        /// <summary>
        /// Constructor that receives the database context through dependency injection
        /// The framework automatically provides this when the controller is created
        /// </summary>
        /// <param name="context">The database context for accessing data</param>
        public BrandsController(ProductDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/brands
        /// Retrieves all brands from the database
        /// </summary>
        /// <returns>List of all brands</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Brand>>> GetBrands()
        {
            // Query the database to get all brands
            var brands = await _context.Brands
                .Select(b => new Brand
                {
                    ID = b.ID,
                    Code = b.Code,
                    Description = b.Description
                })
                .ToListAsync();

            // Return the brands with HTTP 200 OK status
            return Ok(brands);
        }

        /// <summary>
        /// GET /api/brands/{id}
        /// Retrieves a specific brand by its ID
        /// </summary>
        /// <param name="id">The ID of the brand to retrieve</param>
        /// <returns>The brand if found, or 404 Not Found if not found</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Brand>> GetBrand(int id)
        {
            // Query the database to find a brand with the specified ID
            var brand = await _context.Brands.FindAsync(id);

            // If no brand is found, return 404 Not Found
            if (brand == null)
            {
                return NotFound();
            }

            // Return the brand with HTTP 200 OK status
            return Ok(brand);
        }

        /// <summary>
        /// POST /api/brands
        /// Creates a new brand in the database
        /// </summary>
        /// <param name="brand">The brand data to create</param>
        /// <returns>The created brand with its assigned ID</returns>
        [HttpPost]
        public async Task<ActionResult<Brand>> CreateBrand(Brand brand)
        {
            // Add the brand to the database context
            _context.Brands.Add(brand);

            // Save the changes to the database
            await _context.SaveChangesAsync();

            // Return the created brand with HTTP 201 Created status
            // The CreatedAtAction method also includes the location header
            return CreatedAtAction(nameof(GetBrand), new { id = brand.ID }, brand);
        }

        /// <summary>
        /// PUT /api/brands/{id}
        /// Updates an existing brand in the database
        /// </summary>
        /// <param name="id">The ID of the brand to update</param>
        /// <param name="brand">The updated brand data</param>
        /// <returns>No content if successful, or 404 if brand not found</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBrand(int id, Brand brand)
        {
            // Check if the ID in the URL matches the ID in the brand data
            if (id != brand.ID)
            {
                return BadRequest("Brand ID mismatch");
            }

            // Check if the brand exists in the database
            var existingBrand = await _context.Brands.FindAsync(id);
            if (existingBrand == null)
            {
                return NotFound();
            }

            // Update the existing brand with the new data
            existingBrand.Code = brand.Code;
            existingBrand.Description = brand.Description;

            // Mark the entity as modified so Entity Framework knows to update it
            _context.Entry(existingBrand).State = EntityState.Modified;

            try
            {
                // Save the changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrency conflicts (when another user modifies the same record)
                if (!BrandExists(id))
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
        /// DELETE /api/brands/{id}
        /// Deletes a brand from the database
        /// </summary>
        /// <param name="id">The ID of the brand to delete</param>
        /// <returns>No content if successful, or 404 if brand not found</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            // Find the brand to delete
            var brand = await _context.Brands.FindAsync(id);
            
            // If brand doesn't exist, return 404 Not Found
            if (brand == null)
            {
                return NotFound();
            }

            // Remove the brand from the database context
            _context.Brands.Remove(brand);

            // Save the changes to the database
            await _context.SaveChangesAsync();

            // Return HTTP 204 No Content to indicate successful deletion
            return NoContent();
        }

        /// <summary>
        /// Helper method to check if a brand exists in the database
        /// </summary>
        /// <param name="id">The ID of the brand to check</param>
        /// <returns>True if the brand exists, false otherwise</returns>
        private bool BrandExists(int id)
        {
            // Query the database to check if a brand with the given ID exists
            return _context.Brands.Any(e => e.ID == id);
        }
    }
}
