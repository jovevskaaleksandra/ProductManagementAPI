using DataLayer.Data;
using DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Impl
{
    public class ProductService : IProductService
    {
        private readonly ProductsDbContext _context;

        public ProductService(ProductsDbContext context)
        {
            _context = context;
        }
        public async Task<Product> CreateAsync(ProductDTO product)
        {
            var newProduct = new Product
            {
                Name = product.Name,
                Description = product.Description,
                Quantity = product.Quantity
            };

            _context.Products.Add(newProduct);

            try
            {
                await _context.SaveChangesAsync();
                return newProduct;
            }

            catch (Exception ex) 
            {
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex) 
            {  
                throw;
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<Product?> UpdateAsync(int id, ProductDTO updatedProduct)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return null;

            existing.Name = updatedProduct.Name;
            existing.Description = updatedProduct.Description;
            existing.Quantity = updatedProduct.Quantity;

           try
           {
                await _context.SaveChangesAsync();
                return existing;
           }
           catch (Exception ex) 
           {
                throw;
           }
        }
    }
}
