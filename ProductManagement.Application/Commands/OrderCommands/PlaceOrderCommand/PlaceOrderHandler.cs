using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;
using ProjectManagement.Domain.Model;
using static ProductManagement.Application.Commands.OrderCommands.PlaceOrderCommand.PlaceOrderCommand;

namespace ProductManagement.Application.Commands.OrderCommands.PlaceOrderCommand
{
    public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommandRequest, BaseResponse>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductRepository _productRepository;
        public PlaceOrderHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _productRepository = productRepository;
        }
        public async Task<BaseResponse> Handle(PlaceOrderCommandRequest request, CancellationToken cancellationToken)
        {
            var orderDto = request.orderRequestDto;
            if(orderDto.Items == null || !orderDto.Items.Any())
            {
                return new BaseResponse
                {
                    Message = "Order must contain at least one item.",
                    Status = false
                };
            }

            var order = new Order();
            decimal totalAmount = 0m;
            foreach(var item in orderDto.Items)
            {
                var product = await _productRepository.GetProductByIdAsync(item.ProductId);
                if(product == null)
                {
                    return new BaseResponse
                    {
                        Message = $"Product with ID {item.ProductId} not found.",
                        Status = false
                    };
                }

                var orderItem = new OrderItem 
                { 
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice= product.Price
                };
                order.Items.Add(orderItem);
                totalAmount += item.Quantity * product.Price;
            }

            order.TotalAmount = totalAmount;
            await _orderRepository.CreateOrderAsync(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new BaseResponse
            {
                Message = "Order placed successfully.",
                Status = true
            };
        }
    }
}
