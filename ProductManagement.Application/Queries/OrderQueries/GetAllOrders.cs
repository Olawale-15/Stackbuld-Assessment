using Mapster;
using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Queries.OrderQueries
{
    public class GetAllOrders
    {
        // QUERY
        public record GetAllOrdersQuery()
            : IRequest<BaseResponse<ICollection<GetAllOrdersResponse>>>;

        // RESPONSE DTO
        public record GetAllOrdersResponse(Guid Id, DateTime OrderDate, decimal TotalPrice);

        // HANDLER
        public class Handler : IRequestHandler<GetAllOrdersQuery, BaseResponse<ICollection<GetAllOrdersResponse>>>
        {
            private readonly IOrderRepository _orderRepository;

            public Handler(IOrderRepository orderRepository)
            {
                _orderRepository = orderRepository;
            }

            public async Task<BaseResponse<ICollection<GetAllOrdersResponse>>> Handle(
                GetAllOrdersQuery request,
                CancellationToken cancellationToken)
            {
                var orders = await _orderRepository.GetAllOrderAsync();

                if (orders == null || !orders.Any())
                {
                    return new BaseResponse<ICollection<GetAllOrdersResponse>>
                    {
                        Status = false,
                        Message = "No orders found"
                    };
                }

                var mappedOrders = orders.Adapt<ICollection<GetAllOrdersResponse>>();

                return new BaseResponse<ICollection<GetAllOrdersResponse>>
                {
                    Status = true,
                    Message = "Orders retrieved successfully",
                    Data = mappedOrders
                };
            }
        }
    }
}
