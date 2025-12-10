using Mapster;
using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Queries.OrderQueries
{
    public class GetOrder
    {
        // QUERY
        public record GetOrderQuery(Guid Id)
            : IRequest<BaseResponse<GetOrderResponse>>;

        // RESPONSE DTO
        public record GetOrderResponse(Guid Id, DateTime OrderDate, decimal TotalPrice);

        // HANDLER
        public class Handler : IRequestHandler<GetOrderQuery, BaseResponse<GetOrderResponse>>
        {
            private readonly IOrderRepository _orderRepository;

            public Handler(IOrderRepository orderRepository)
            {
                _orderRepository = orderRepository;
            }

            public async Task<BaseResponse<GetOrderResponse>> Handle(
                GetOrderQuery request,
                CancellationToken cancellationToken)
            {
                var order = await _orderRepository.GetOrderByIdAsync(request.Id);

                if (order == null)
                {
                    return new BaseResponse<GetOrderResponse>
                    {
                        Status = false,
                        Message = "Order not found"
                    };
                }

                var mapped = order.Adapt<GetOrderResponse>();

                return new BaseResponse<GetOrderResponse>
                {
                    Status = true,
                    Message = "Order retrieved successfully",
                    Data = mapped
                };
            }
        }
    }
}
