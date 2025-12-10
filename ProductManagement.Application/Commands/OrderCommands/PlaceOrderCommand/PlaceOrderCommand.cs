using MediatR;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Commands.OrderCommands.PlaceOrderCommand
{
    public class PlaceOrderCommand
    {
        public record PlaceOrderCommandRequest(OrderRequestDto orderRequestDto): IRequest<BaseResponse>;
    }
}
