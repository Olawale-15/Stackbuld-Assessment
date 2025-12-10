using ProjectManagement.Domain.Model;
using System.Linq.Expressions;

namespace ProductManagement.Application.Interfaces.IRepositories
{
    public interface IProductRepository
    {
        Task<Product> CreateProductAsync(Product product);
        bool DeleteProduct(Product product);
        Product UpdateProduct(Product product);
        Task<Product?> GetProductAsync(Expression<Func<Product, bool>> predicate);
        Task<Product?> GetProductByIdAsync(Guid id);
        Task<ICollection<Product>> GetAllProductsAsync();
    }
}
