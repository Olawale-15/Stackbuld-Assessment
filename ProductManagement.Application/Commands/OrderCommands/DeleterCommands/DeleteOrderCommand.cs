using MediatR;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Commands.OrderCommands.DeleterCommands
{
    public class DeleteOrderCommand
    {
        public record DeleteOrderRequest(Guid Id) : IRequest<BaseResponse>; 
    }
}
