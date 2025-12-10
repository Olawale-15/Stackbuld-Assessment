using Microsoft.EntityFrameworkCore;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Infrastructure.Context;
using ProjectManagement.Domain.Model;
using System.Linq.Expressions;

namespace ProductManagement.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            return order;
        }

        public bool DeleteOrder(Order order)
        {
             _context.Orders.Remove(order);
            return true;
        }

        public async Task<ICollection<Order>> GetAllOrderAsync() => await _context.Orders.ToListAsync();

        public async Task<Order?> GetOrderAsync(Expression<Func<Order, bool>> predicate) => await _context.Orders.FirstOrDefaultAsync(predicate);


        public async Task<Order?> GetOrderByIdAsync(Guid id) => await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);


        public Order UpdateOrder(Order order)
        {
            _context.Orders.Update(order);
            return order;
        }
    }
}
