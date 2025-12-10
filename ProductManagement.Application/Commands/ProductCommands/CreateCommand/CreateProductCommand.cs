using MediatR;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Commands.ProductCommands.CreateCommand
{
    public class CreateProductCommand
    {
        public record CreateProductCommandRequest(string Name, string Description, decimal Price, int StockQuantity): IRequest<BaseResponse>;
    }
}
