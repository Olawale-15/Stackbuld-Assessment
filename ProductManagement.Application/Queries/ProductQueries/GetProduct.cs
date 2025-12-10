using Mapster;
using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Queries.ProductQueries
{
    public class GetProduct
    {
        // QUERY
        public record GetProductQuery(Guid Id)
            : IRequest<BaseResponse<GetProductResponse>>;

        // RESPONSE DTO
        public record GetProductResponse(Guid Id, string Name, string Description, decimal Price, int Quantity);

        // HANDLER
        public class Handler : IRequestHandler<GetProductQuery, BaseResponse<GetProductResponse>>
        {
            private readonly IProductRepository _productRepository;

            public Handler(IProductRepository productRepository)
            {
                _productRepository = productRepository;
            }

            public async Task<BaseResponse<GetProductResponse>> Handle(
                GetProductQuery request,
                CancellationToken cancellationToken)
            {
                var product = await _productRepository.GetProductByIdAsync(request.Id);

                if (product == null)
                {
                    return new BaseResponse<GetProductResponse>
                    {
                        Status = false,
                        Message = "Product not found"
                    };
                }

                var mapped = product.Adapt<GetProductResponse>();

                return new BaseResponse<GetProductResponse>
                {
                    Status = true,
                    Message = "Product retrieved successfully",
                    Data = mapped
                };
            }
        }
    }
}
