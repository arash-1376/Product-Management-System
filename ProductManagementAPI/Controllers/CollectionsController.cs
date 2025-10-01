using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;
using ProductManagementAPI.DTOs;

namespace ProductManagementAPI.Controllers
{
    /// <summary>
    /// CollectionsController handles all HTTP requests related to collections
    /// This controller provides CRUD operations (Create, Read, Update, Delete) for collections
    /// </summary>
    [ApiController] // This attribute marks this class as an API controller
    [Route("api/[controller]")] // This sets the base route to /api/collections
    public class CollectionsController : ControllerBase
    {
        // Private field to hold the database context
        // This allows us to interact with the database
        private readonly ProductDbContext _context;

        /// <summary>
        /// Constructor that receives the database context through dependency injection
        /// The framework automatically provides this when the controller is created
        /// </summary>
        /// <param name="context">The database context for accessing data</param>
        public CollectionsController(ProductDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/collections
        /// Retrieves all collections from the database
        /// </summary>
        /// <returns>List of all collections</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Collection>>> GetCollections()
        {
            // Query the database to get all collections with their brand information
            var collections = await _context.Collections
                .Include(c => c.Brand) // Include the brand information
                .ToListAsync();

            // Return the collections with HTTP 200 OK status
            return Ok(collections);
        }

        /// <summary>
        /// GET /api/collections/{id}
        /// Retrieves a specific collection by its ID
        /// </summary>
        /// <param name="id">The ID of the collection to retrieve</param>
        /// <returns>The collection if found, or 404 Not Found if not found</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Collection>> GetCollection(int id)
        {
            // Query the database to find a collection with the specified ID
            var collection = await _context.Collections
                .Include(c => c.Brand) // Include the brand information
                .FirstOrDefaultAsync(c => c.ID == id);

            // If no collection is found, return 404 Not Found
            if (collection == null)
            {
                return NotFound();
            }

            // Return the collection with HTTP 200 OK status
            return Ok(collection);
        }

        /// <summary>
        /// POST /api/collections
        /// Creates a new collection in the database
        /// </summary>
        /// <param name="collection">The collection data to create</param>
        /// <returns>The created collection with its assigned ID</returns>
        [HttpPost]
        public async Task<ActionResult<Collection>> CreateCollection(CreateCollectionDto dto)
        {
            // Validate that the brand exists
            var brandExists = await _context.Brands.AnyAsync(b => b.ID == dto.FIDBrand);
            if (!brandExists)
            {
                return BadRequest($"Brand with ID {dto.FIDBrand} does not exist.");
            }

            // Create the collection entity from the DTO
            var collection = new Collection
            {
                Code = dto.Code,
                Description = dto.Description,
                FIDBrand = dto.FIDBrand
            };

            // Add the collection to the database context
            _context.Collections.Add(collection);

            // Save the changes to the database
            await _context.SaveChangesAsync();

            // Return the created collection with HTTP 201 Created status
            // The CreatedAtAction method also includes the location header
            return CreatedAtAction(nameof(GetCollection), new { id = collection.ID }, collection);
        }

        /// <summary>
        /// PUT /api/collections/{id}
        /// Updates an existing collection in the database
        /// </summary>
        /// <param name="id">The ID of the collection to update</param>
        /// <param name="collection">The updated collection data</param>
        /// <returns>No content if successful, or 404 if collection not found</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCollection(int id, Collection collection)
        {
            // Check if the ID in the URL matches the ID in the collection data
            if (id != collection.ID)
            {
                return BadRequest("Collection ID mismatch");
            }

            // Check if the collection exists in the database
            var existingCollection = await _context.Collections.FindAsync(id);
            if (existingCollection == null)
            {
                return NotFound();
            }

            // Validate that the brand exists
            var brandExists = await _context.Brands.AnyAsync(b => b.ID == collection.FIDBrand);
            if (!brandExists)
            {
                return BadRequest($"Brand with ID {collection.FIDBrand} does not exist.");
            }

            // Update the existing collection with the new data
            existingCollection.FIDBrand = collection.FIDBrand;
            existingCollection.Code = collection.Code;
            existingCollection.Description = collection.Description;

            // Mark the entity as modified so Entity Framework knows to update it
            _context.Entry(existingCollection).State = EntityState.Modified;

            try
            {
                // Save the changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrency conflicts (when another user modifies the same record)
                if (!CollectionExists(id))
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
        /// DELETE /api/collections/{id}
        /// Deletes a collection from the database
        /// </summary>
        /// <param name="id">The ID of the collection to delete</param>
        /// <returns>No content if successful, or 404 if collection not found</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCollection(int id)
        {
            // Find the collection to delete
            var collection = await _context.Collections.FindAsync(id);
            
            // If collection doesn't exist, return 404 Not Found
            if (collection == null)
            {
                return NotFound();
            }

            // Remove the collection from the database context
            _context.Collections.Remove(collection);

            // Save the changes to the database
            await _context.SaveChangesAsync();

            // Return HTTP 204 No Content to indicate successful deletion
            return NoContent();
        }

        /// <summary>
        /// Helper method to check if a collection exists in the database
        /// </summary>
        /// <param name="id">The ID of the collection to check</param>
        /// <returns>True if the collection exists, false otherwise</returns>
        private bool CollectionExists(int id)
        {
            // Query the database to check if a collection with the given ID exists
            return _context.Collections.Any(e => e.ID == id);
        }
    }
}
