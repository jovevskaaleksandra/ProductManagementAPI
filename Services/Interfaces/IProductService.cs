using DataLayer.Models;
using Services.DTOs;

namespace Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(ProductDTO product);
        Task<Product?> UpdateAsync(int id, ProductDTO updatedProduct);
        Task<bool> DeleteAsync(int id);
    }
}
