using ProjectManagement.Domain.Model;
using System.Linq.Expressions;

namespace ProductManagement.Application.Interfaces.IRepositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);
        bool DeleteOrder(Order order);
        Order UpdateOrder(Order order);
        Task<Order?> GetOrderAsync(Expression<Func<Order, bool>> predicate);
        Task<Order?> GetOrderByIdAsync(Guid id);
        Task<ICollection<Order>> GetAllOrderAsync();
    }
}
