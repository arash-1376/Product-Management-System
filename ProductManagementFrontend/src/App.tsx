import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './App.css';

// Define the Product interface to match the backend model
interface Product {
  id: number;
  code: string;
  description: string;
  extendedDescription?: string;
  tsins: string;
  fidBrand?: number;
  fidCollection?: number;
  brand?: {
    id: number;
    code: string;
    description: string;
  };
  collection?: {
    id: number;
    code: string;
    description: string;
  };
}

// Define the form data interface for creating/editing products
interface ProductFormData {
  code: string;
  description: string;
  extendedDescription: string;
  fidBrand?: number;
  fidCollection?: number;
}

// Main App component
const App: React.FC = () => {
  // State for managing products list
  const [products, setProducts] = useState<Product[]>([]);
  
  // State for managing loading status
  const [loading, setLoading] = useState<boolean>(true);
  
  // State for managing error messages
  const [error, setError] = useState<string>('');
  
  // State for managing success messages
  const [success, setSuccess] = useState<string>('');
  
  // State for managing modal visibility
  const [showModal, setShowModal] = useState<boolean>(false);
  
  // State for managing edit mode
  const [editingProduct, setEditingProduct] = useState<Product | null>(null);
  
  // State for managing form data
  const [formData, setFormData] = useState<ProductFormData>({
    code: '',
    description: '',
    extendedDescription: '',
    fidBrand: undefined,
    fidCollection: undefined
  });
  
  // State for managing file upload
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  
  // State for managing import status
  const [importing, setImporting] = useState<boolean>(false);
  
  // State for managing brands and collections
  const [brands, setBrands] = useState<any[]>([]);
  const [collections, setCollections] = useState<any[]>([]);
  const [showBrandModal, setShowBrandModal] = useState<boolean>(false);
  const [showCollectionModal, setShowCollectionModal] = useState<boolean>(false);
  const [brandFormData, setBrandFormData] = useState({ code: '', description: '' });
  const [collectionFormData, setCollectionFormData] = useState({ code: '', description: '', fidBrand: '' });

  // API base URL - this should match your backend API URL
  const API_BASE_URL = 'http://localhost:5263/api';

  // Fetch products from the API
  const fetchProducts = async () => {
    try {
      setLoading(true);
      setError('');
      
      // Make GET request to fetch all products
      const response = await axios.get<Product[]>(`${API_BASE_URL}/products`);
      
      // Update the products state with the response data
      setProducts(response.data);
    } catch (err) {
      // Handle errors and set error message
      setError('Failed to fetch products. Please check if the API is running.');
      console.error('Error fetching products:', err);
    } finally {
      setLoading(false);
    }
  };

  // Fetch brands from the API
  const fetchBrands = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/brands`);
      setBrands(response.data);
    } catch (err) {
      console.error('Error fetching brands:', err);
    }
  };

  // Fetch collections from the API
  const fetchCollections = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/collections`);
      setCollections(response.data);
    } catch (err) {
      console.error('Error fetching collections:', err);
    }
  };

  // Load data when component mounts
  useEffect(() => {
    fetchProducts();
    fetchBrands();
    fetchCollections();
  }, []);

  // Handle form input changes
  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    
    // Update form data state
    setFormData(prev => ({
      ...prev,
      [name]: value === '' ? undefined : value
    }));
  };

  // Handle form submission
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    try {
      setError('');
      setSuccess('');
      
      if (editingProduct) {
        // Update existing product
        await axios.put(`${API_BASE_URL}/products/${editingProduct.ID}`, {
          ...formData,
          ID: editingProduct.ID
        });
        setSuccess('Product updated successfully!');
      } else {
        // Create new product
        await axios.post(`${API_BASE_URL}/products`, formData);
        setSuccess('Product created successfully!');
      }
      
      // Close modal and refresh products list
      setShowModal(false);
      setEditingProduct(null);
      setFormData({
        Code: '',
        Description: '',
        ExtendedDescription: '',
        FIDBrand: undefined,
        FIDCollection: undefined
      });
      
      // Refresh the products list
      await fetchProducts();
    } catch (err) {
      setError('Failed to save product. Please try again.');
      console.error('Error saving product:', err);
    }
  };

  // Handle edit button click
  const handleEdit = (product: Product) => {
    setEditingProduct(product);
    setFormData({
      Code: product.Code,
      Description: product.Description,
      ExtendedDescription: product.ExtendedDescription || '',
      FIDBrand: product.FIDBrand,
      FIDCollection: product.FIDCollection
    });
    setShowModal(true);
  };

  // Handle delete button click
  const handleDelete = async (id: number) => {
    if (window.confirm('Are you sure you want to delete this product?')) {
      try {
        setError('');
        
        // Make DELETE request to remove the product
        await axios.delete(`${API_BASE_URL}/products/${id}`);
        
        setSuccess('Product deleted successfully!');
        
        // Refresh the products list
        await fetchProducts();
      } catch (err) {
        setError('Failed to delete product. Please try again.');
        console.error('Error deleting product:', err);
      }
    }
  };

  // Handle file selection for import
  const handleFileSelect = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      setSelectedFile(file);
    }
  };

  // Handle Excel import
  const handleImport = async (isUpdate: boolean = false) => {
    if (!selectedFile) {
      setError('Please select a file to import.');
      return;
    }

    try {
      setImporting(true);
      setError('');
      setSuccess('');

      // Create FormData to send the file
      const formData = new FormData();
      formData.append('file', selectedFile);

      // Choose the appropriate endpoint based on operation type
      const endpoint = isUpdate ? 'update-products' : 'products';
      
      // Make POST request to import the file
      const response = await axios.post(`${API_BASE_URL}/import/${endpoint}`, formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });

      const operation = isUpdate ? 'updated' : 'imported';
      setSuccess(`Successfully ${operation} ${response.data.ImportedCount || response.data.UpdatedCount} products!`);
      
      // Clear the selected file
      setSelectedFile(null);
      
      // Refresh the products list
      await fetchProducts();
    } catch (err) {
      setError('Failed to import file. Please check the file format and try again.');
      console.error('Error importing file:', err);
    } finally {
      setImporting(false);
    }
  };

  // Clear messages after 5 seconds
  useEffect(() => {
    if (success || error) {
      const timer = setTimeout(() => {
        setSuccess('');
        setError('');
      }, 5000);
      return () => clearTimeout(timer);
    }
  }, [success, error]);

  return (
    <div className="App">
      {/* Header */}
      <header className="header">
        <h1>Product Management System</h1>
      </header>

      <div className="container">
        {/* Success/Error Messages */}
        {success && (
          <div className="alert alert-success">
            {success}
          </div>
        )}
        
        {error && (
          <div className="alert alert-error">
            {error}
          </div>
        )}

        {/* Action Buttons */}
        <div className="card">
          <h2>Actions</h2>
          <button 
            className="btn btn-success" 
            onClick={() => {
              setEditingProduct(null);
              setFormData({
                code: '',
                description: '',
                extendedDescription: '',
                fidBrand: undefined,
                fidCollection: undefined
              });
              setShowModal(true);
            }}
          >
            Add New Product
          </button>
          
          <button 
            className="btn" 
            onClick={() => {
              setBrandFormData({ code: '', description: '' });
              setShowBrandModal(true);
            }}
          >
            Add Brand
          </button>
          
          <button 
            className="btn" 
            onClick={() => {
              setCollectionFormData({ code: '', description: '', fidBrand: '' });
              setShowCollectionModal(true);
            }}
          >
            Add Collection
          </button>
          
          <button 
            className="btn" 
            onClick={fetchProducts}
            disabled={loading}
          >
            Refresh Products
          </button>
        </div>

        {/* File Import Section */}
        <div className="card">
          <h2>Import Products from Excel</h2>
          <div className="file-upload">
            <input
              type="file"
              accept=".xlsx,.xls"
              onChange={handleFileSelect}
              style={{ marginBottom: '10px' }}
            />
            {selectedFile && (
              <p>Selected file: {selectedFile.name}</p>
            )}
            <div>
              <button
                className="btn btn-success"
                onClick={() => handleImport(false)}
                disabled={!selectedFile || importing}
              >
                {importing ? 'Importing...' : 'Import New Products'}
              </button>
              <button
                className="btn"
                onClick={() => handleImport(true)}
                disabled={!selectedFile || importing}
              >
                {importing ? 'Updating...' : 'Update Existing Products'}
              </button>
            </div>
          </div>
        </div>

        {/* Products List */}
        <div className="card">
          <h2>Products List</h2>
          
          {loading ? (
            <div className="spinner"></div>
          ) : (
            <table className="table">
              <thead>
                <tr>
                  <th>Code</th>
                  <th>Description</th>
                  <th>Extended Description</th>
                  <th>Brand</th>
                  <th>Collection</th>
                  <th>Created</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {products.map((product) => (
                  <tr key={product.ID}>
                    <td>{product.Code}</td>
                    <td>{product.Description}</td>
                    <td>{product.ExtendedDescription || '-'}</td>
                    <td>{product.Brand?.Description || '-'}</td>
                    <td>{product.Collection?.Description || '-'}</td>
                    <td>{new Date(product.TSINS).toLocaleDateString()}</td>
                    <td>
                      <button
                        className="btn"
                        onClick={() => handleEdit(product)}
                      >
                        Edit
                      </button>
                      <button
                        className="btn btn-danger"
                        onClick={() => handleDelete(product.ID)}
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
          
          {!loading && products.length === 0 && (
            <p>No products found. Add some products or import from Excel.</p>
          )}
        </div>
      </div>

      {/* Modal for Add/Edit Product */}
      {showModal && (
        <div className="modal show">
          <div className="modal-content">
            <span className="close" onClick={() => setShowModal(false)}>&times;</span>
            <h2>{editingProduct ? 'Edit Product' : 'Add New Product'}</h2>
            
            <form onSubmit={handleSubmit}>
              <div className="form-group">
                <label htmlFor="Code">Product Code:</label>
                <input
                  type="text"
                  id="Code"
                  name="Code"
                  value={formData.Code}
                  onChange={handleInputChange}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="Description">Description:</label>
                <input
                  type="text"
                  id="Description"
                  name="Description"
                  value={formData.Description}
                  onChange={handleInputChange}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="ExtendedDescription">Extended Description:</label>
                <textarea
                  id="ExtendedDescription"
                  name="ExtendedDescription"
                  value={formData.ExtendedDescription}
                  onChange={handleInputChange}
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="FIDBrand">Brand (optional):</label>
                <select
                  id="FIDBrand"
                  name="FIDBrand"
                  value={formData.FIDBrand || ''}
                  onChange={handleInputChange}
                >
                  <option value="">Select a brand</option>
                  {brands.map(brand => (
                    <option key={brand.ID} value={brand.ID}>
                      {brand.Description} ({brand.Code})
                    </option>
                  ))}
                </select>
              </div>
              
              <div className="form-group">
                <label htmlFor="FIDCollection">Collection (optional):</label>
                <select
                  id="FIDCollection"
                  name="FIDCollection"
                  value={formData.FIDCollection || ''}
                  onChange={handleInputChange}
                >
                  <option value="">Select a collection</option>
                  {collections.map(collection => (
                    <option key={collection.ID} value={collection.ID}>
                      {collection.Description} ({collection.Code})
                    </option>
                  ))}
                </select>
              </div>
              
              <div>
                <button type="submit" className="btn btn-success">
                  {editingProduct ? 'Update Product' : 'Create Product'}
                </button>
                <button 
                  type="button" 
                  className="btn" 
                  onClick={() => setShowModal(false)}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Brand Modal */}
      {showBrandModal && (
        <div className="modal show">
          <div className="modal-content">
            <span className="close" onClick={() => setShowBrandModal(false)}>&times;</span>
            <h2>Add New Brand</h2>
            
            <form onSubmit={async (e) => {
              e.preventDefault();
              try {
                await axios.post(`${API_BASE_URL}/brands`, {
                  Code: brandFormData.Code,
                  Description: brandFormData.Description
                });
                setSuccess('Brand added successfully!');
                setShowBrandModal(false);
                setBrandFormData({ Code: '', Description: '' });
                fetchBrands();
              } catch (err) {
                setError('Failed to add brand');
              }
            }}>
              <div className="form-group">
                <label htmlFor="brandCode">Brand Code:</label>
                <input
                  type="text"
                  id="brandCode"
                  value={brandFormData.Code}
                  onChange={(e) => setBrandFormData({...brandFormData, Code: e.target.value})}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="brandDescription">Description:</label>
                <input
                  type="text"
                  id="brandDescription"
                  value={brandFormData.Description}
                  onChange={(e) => setBrandFormData({...brandFormData, Description: e.target.value})}
                  required
                />
              </div>
              
              <div>
                <button type="submit" className="btn btn-success">Create Brand</button>
                <button type="button" className="btn" onClick={() => setShowBrandModal(false)}>Cancel</button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Collection Modal */}
      {showCollectionModal && (
        <div className="modal show">
          <div className="modal-content">
            <span className="close" onClick={() => setShowCollectionModal(false)}>&times;</span>
            <h2>Add New Collection</h2>
            
            <form onSubmit={async (e) => {
              e.preventDefault();
              try {
                await axios.post(`${API_BASE_URL}/collections`, {
                  Code: collectionFormData.Code,
                  Description: collectionFormData.Description,
                  FIDBrand: parseInt(collectionFormData.FIDBrand)
                });
                setSuccess('Collection added successfully!');
                setShowCollectionModal(false);
                setCollectionFormData({ Code: '', Description: '', FIDBrand: '' });
                fetchCollections();
              } catch (err) {
                setError('Failed to add collection');
              }
            }}>
              <div className="form-group">
                <label htmlFor="collectionCode">Collection Code:</label>
                <input
                  type="text"
                  id="collectionCode"
                  value={collectionFormData.Code}
                  onChange={(e) => setCollectionFormData({...collectionFormData, Code: e.target.value})}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="collectionDescription">Description:</label>
                <input
                  type="text"
                  id="collectionDescription"
                  value={collectionFormData.Description}
                  onChange={(e) => setCollectionFormData({...collectionFormData, Description: e.target.value})}
                  required
                />
              </div>
              
              <div className="form-group">
                <label htmlFor="collectionBrand">Brand:</label>
                <select
                  id="collectionBrand"
                  value={collectionFormData.FIDBrand}
                  onChange={(e) => setCollectionFormData({...collectionFormData, FIDBrand: e.target.value})}
                  required
                >
                  <option value="">Select a brand</option>
                  {brands.map(brand => (
                    <option key={brand.ID} value={brand.ID}>
                      {brand.Description} ({brand.Code})
                    </option>
                  ))}
                </select>
              </div>
              
              <div>
                <button type="submit" className="btn btn-success">Create Collection</button>
                <button type="button" className="btn" onClick={() => setShowCollectionModal(false)}>Cancel</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default App;
