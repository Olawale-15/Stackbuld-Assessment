using MediatR;
using Microsoft.AspNetCore.Mvc;
using static ProductManagement.Application.Commands.ProductCommands.CreateCommand.CreateProductCommand;
using static ProductManagement.Application.Commands.ProductCommands.UpdateCommand.UpdateProductCommand;
using static ProductManagement.Application.Commands.ProductCommands.DeleteCommand.DeleteProductCommand;
using static ProductManagement.Application.Queries.ProductQueries.GetAllProducts;
using static ProductManagement.Application.Queries.ProductQueries.GetProduct;

namespace ProductManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductCommandRequest request)
        {
            var result = await _mediator.Send(request);
            if (!result.Status) return BadRequest(result);
            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductCommandRequest request)
        {
            if (id != request.id)
                return BadRequest(new { Status = false, Message = "Id mismatch" });

            var result = await _mediator.Send(request);
            if (!result.Status) return BadRequest(result);
            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var result = await _mediator.Send(new DeleteProductRequest(id));
            if (!result.Status) return NotFound(result);
            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var result = await _mediator.Send(new GetProductQuery(id));
            if (!result.Status) return NotFound(result);
            return Ok(result);
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _mediator.Send(new GetAllProductQuery());
            if (!result.Status) return NotFound(result);
            return Ok(result);
        }
    }
}
