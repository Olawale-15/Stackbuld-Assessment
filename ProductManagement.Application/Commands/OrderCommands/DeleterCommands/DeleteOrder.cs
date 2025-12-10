using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Commands.OrderCommands.DeleterCommands
{
    public class DeleteOrder
    {
        // REQUEST DTO
        public record DeleteOrderRequest(Guid Id) : IRequest<BaseResponse>;

        // HANDLER
        public class Handler : IRequestHandler<DeleteOrderRequest, BaseResponse>
        {
            private readonly IOrderRepository _orderRepository;
            private readonly IUnitOfWork _unitOfWork;

            public Handler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
            {
                _orderRepository = orderRepository;
                _unitOfWork = unitOfWork;

            }

            public async Task<BaseResponse> Handle(DeleteOrderRequest request, CancellationToken cancellationToken)
            {
                // Retrieve order from repository
                var order = await _orderRepository.GetOrderByIdAsync(request.Id);
                if (order == null)
                {
                    return new BaseResponse
                    {
                        Message = "Order not found",
                        Status = false
                    };
                }

                // Delete order
                _orderRepository.DeleteOrder(order);

                // Commit changes
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new BaseResponse
                {
                    Message = "Order deleted successfully",
                    Status = true
                };
            }
        }
    }
}
