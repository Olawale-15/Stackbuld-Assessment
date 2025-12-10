using MediatR;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Commands.ProductCommands.DeleteCommand
{
    public class DeleteProductCommand
    {
        public record DeleteProductRequest(Guid Id): IRequest<BaseResponse>;
    }
}
