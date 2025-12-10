using Mapster;
using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;
using static ProductManagement.Application.Commands.ProductCommands.UpdateCommand.UpdateProductCommand;

namespace ProductManagement.Application.Commands.ProductCommands.UpdateCommand
{
    public class UpdateProduct
    {
        public class Handler : IRequestHandler<UpdateProductCommandRequest, BaseResponse>
        {
            private readonly IProductRepository _productRepository;
            private readonly IUnitOfWork _unitOfWork;

            public Handler(IProductRepository productRepository, IUnitOfWork unitOfWork)
            {
                _productRepository = productRepository;
                _unitOfWork = unitOfWork;
            }

            public async Task<BaseResponse> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
            {
                var findExistingProduct = await _productRepository.GetProductByIdAsync(request.id);
                if(findExistingProduct == null)
                {
                    return new BaseResponse
                    {
                        Message = "Produt not found",
                        Status = false
                    };

                }

                findExistingProduct.Name = request.Name;
                findExistingProduct.Description = request.Description;
                findExistingProduct.Price = request.Price;
                findExistingProduct.SockQuantity = request.StockQuantity;
                _productRepository.UpdateProduct(findExistingProduct);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var updatedProduct = findExistingProduct.Adapt < BaseResponse>();
                return new BaseResponse<BaseResponse>
                {
                    Message = "Updated Successfully",
                    Status = true,
                    Data = updatedProduct
                };
            }
        }
    }
}
