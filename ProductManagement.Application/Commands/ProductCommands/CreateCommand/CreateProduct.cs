using Mapster;
using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;
using ProjectManagement.Domain.Model;
using static ProductManagement.Application.Commands.ProductCommands.CreateCommand.CreateProductCommand;

namespace ProductManagement.Application.Commands.ProductCommands.CreateCommand
{
    public class CreateProduct
    {
        public class Handler : IRequestHandler<CreateProductCommandRequest, BaseResponse>
        {
            private readonly IProductRepository _productRepository;
            private readonly IUnitOfWork _unitOfWork;

            public Handler(IProductRepository productRepository, IUnitOfWork unitOfWork)
            {
                _productRepository = productRepository;
                _unitOfWork = unitOfWork;
            }

            public  async Task<BaseResponse> Handle(CreateProductCommandRequest request, CancellationToken cancellationToken)
            {
             
                var product = new Product(request.Name,
                    request.Description,
                    request.Price,
                    request.StockQuantity
                );
                await _productRepository.CreateProductAsync(product);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return product.Adapt<BaseResponse>();
            }
        }
    }
}
