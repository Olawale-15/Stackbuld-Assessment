using MediatR;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Commands.ProductCommands.UpdateCommand
{
    public class UpdateProductCommand
    {
        public record UpdateProductCommandRequest(Guid id,string Name, string Description, decimal Price, int StockQuantity) : IRequest<BaseResponse>;
    }
}
