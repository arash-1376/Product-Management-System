using ProductManagementAPI.Models;

namespace ProductManagementAPI.Services
{
    /// <summary>
    /// Interface for Excel import service
    /// This defines the contract for importing products from Excel files
    /// </summary>
    public interface IExcelImportService
    {
        /// <summary>
        /// Imports products from an Excel file
        /// </summary>
        /// <param name="filePath">Path to the Excel file to import</param>
        /// <returns>Number of products imported</returns>
        Task<int> ImportProductsAsync(string filePath);

        /// <summary>
        /// Updates existing products from an Excel file
        /// </summary>
        /// <param name="filePath">Path to the Excel file to import</param>
        /// <returns>Number of products updated</returns>
        Task<int> UpdateProductsAsync(string filePath);
    }
}
