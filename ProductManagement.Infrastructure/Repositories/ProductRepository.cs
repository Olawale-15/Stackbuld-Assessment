using Microsoft.EntityFrameworkCore;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Infrastructure.Context;
using ProjectManagement.Domain.Model;
using System.Linq.Expressions;

namespace ProductManagement.Infrastructure.Repositories
{
    public class ProductRepository:IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            return product;
        }

        public bool DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
            return true;
        }

        public async Task<ICollection<Product>> GetAllProductsAsync() => await _context.Products.ToListAsync();


        public async Task<Product?> GetProductAsync(Expression<Func<Product, bool>> predicate) => await _context.Products.FirstOrDefaultAsync(predicate);


        public async Task<Product?> GetProductByIdAsync(Guid id) => await _context.Products.FirstOrDefaultAsync(p => p.Id == id);


        public Product UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            return product;
        }
    }
}
