using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Services;

namespace ProductManagementAPI.Controllers
{
    /// <summary>
    /// ImportController handles Excel file import operations
    /// This controller provides endpoints for importing and updating products from Excel files
    /// </summary>
    [ApiController] // This attribute marks this class as an API controller
    [Route("api/[controller]")] // This sets the base route to /api/import
    public class ImportController : ControllerBase
    {
        // Private field to hold the Excel import service
        private readonly IExcelImportService _excelImportService;

        /// <summary>
        /// Constructor that receives the Excel import service through dependency injection
        /// </summary>
        /// <param name="excelImportService">The service for handling Excel imports</param>
        public ImportController(IExcelImportService excelImportService)
        {
            _excelImportService = excelImportService;
        }

        /// <summary>
        /// POST /api/import/products
        /// Imports new products from an uploaded Excel file
        /// </summary>
        /// <param name="file">The Excel file to import</param>
        /// <returns>Result of the import operation</returns>
        [HttpPost("products")]
        public async Task<IActionResult> ImportProducts(IFormFile file)
        {
            // Check if a file was uploaded
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            // Check if the file is an Excel file
            if (!file.FileName.EndsWith(".xlsx") && !file.FileName.EndsWith(".xls"))
            {
                return BadRequest("Only Excel files (.xlsx, .xls) are allowed");
            }

            try
            {
                // Create a temporary file path to save the uploaded file
                var tempFilePath = Path.GetTempFileName();

                // Save the uploaded file to the temporary location
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Import products from the Excel file
                int importedCount = await _excelImportService.ImportProductsAsync(tempFilePath);

                // Clean up the temporary file
                System.IO.File.Delete(tempFilePath);

                // Return success response with the number of products imported
                return Ok(new { message = $"Successfully imported {importedCount} products", importedCount });
            }
            catch (Exception ex)
            {
                // Return error response if something goes wrong
                return StatusCode(500, new { message = "Error importing products", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/import/update-products
        /// Updates existing products from an uploaded Excel file
        /// </summary>
        /// <param name="file">The Excel file to import</param>
        /// <returns>Result of the update operation</returns>
        [HttpPost("update-products")]
        public async Task<IActionResult> UpdateProducts(IFormFile file)
        {
            // Check if a file was uploaded
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            // Check if the file is an Excel file
            if (!file.FileName.EndsWith(".xlsx") && !file.FileName.EndsWith(".xls"))
            {
                return BadRequest("Only Excel files (.xlsx, .xls) are allowed");
            }

            try
            {
                // Create a temporary file path to save the uploaded file
                var tempFilePath = Path.GetTempFileName();

                // Save the uploaded file to the temporary location
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Update products from the Excel file
                int updatedCount = await _excelImportService.UpdateProductsAsync(tempFilePath);

                // Clean up the temporary file
                System.IO.File.Delete(tempFilePath);

                // Return success response with the number of products updated
                return Ok(new { message = $"Successfully updated {updatedCount} products", updatedCount });
            }
            catch (Exception ex)
            {
                // Return error response if something goes wrong
                return StatusCode(500, new { message = "Error updating products", error = ex.Message });
            }
        }
    }
}
