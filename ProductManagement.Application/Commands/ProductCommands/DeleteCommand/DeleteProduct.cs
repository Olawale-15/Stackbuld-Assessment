using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;
using static ProductManagement.Application.Commands.ProductCommands.DeleteCommand.DeleteProductCommand;

namespace ProductManagement.Application.Commands.ProductCommands.DeleteCommand
{
    public class DeleteProduct
    {
        public class Handler : IRequestHandler<DeleteProductRequest, BaseResponse>
        {
            private readonly IProductRepository _productRepository;
            private readonly IUnitOfWork _unitOfWork;

            public Handler(IProductRepository productRepository, IUnitOfWork unitOfWork)
            {
                _productRepository = productRepository;
                _unitOfWork = unitOfWork;
            }

            public async Task<BaseResponse> Handle(DeleteProductRequest request, CancellationToken cancellationToken)
            {
                var deleteProduct = await _productRepository.GetProductByIdAsync(request.Id);
                if (deleteProduct == null)
                {
                    return new BaseResponse
                    {
                        Message = "Product not found",
                        Status = true
                    };
                }

                _productRepository.DeleteProduct(deleteProduct);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return new BaseResponse
                {
                    Message = "Product deleted successfully",
                    Status = true
                };
            }
        }
    }
}
