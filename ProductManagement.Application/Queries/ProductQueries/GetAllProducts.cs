using Mapster;
using MediatR;
using ProductManagement.Application.Interfaces.IRepositories;
using ProductManagement.Application.Response;

namespace ProductManagement.Application.Queries.ProductQueries
{
    public class GetAllProducts
    {
        // QUERY
        public record GetAllProductQuery() : IRequest<BaseResponse<ICollection<GetAllProductResponse>>>;

        // RESPONSE DTO
        public record GetAllProductResponse(Guid Id, string Name, string Description, decimal Price, int Quantity);

        // HANDLER
        public class Handler : IRequestHandler<GetAllProductQuery, BaseResponse<ICollection<GetAllProductResponse>>>
        {
            private readonly IProductRepository _productRepository;

            public Handler(IProductRepository productRepository)
            {
                _productRepository = productRepository;
            }

            public async Task<BaseResponse<ICollection<GetAllProductResponse>>> Handle(
                GetAllProductQuery request,
                CancellationToken cancellationToken)
            {
                var products = await _productRepository.GetAllProductsAsync();

                if (products == null || products.Count == 0)
                {
                    return new BaseResponse<ICollection<GetAllProductResponse>>
                    {
                        Message = "No products found",
                        Status = false
                    };
                }

                // Map domain model → response DTO
                var mapped = products.Adapt<ICollection<GetAllProductResponse>>();

                return new BaseResponse<ICollection<GetAllProductResponse>>
                {
                    Message = "Products retrieved successfully",
                    Status = true,
                    Data = mapped
                };
            }
        }
    }
}
