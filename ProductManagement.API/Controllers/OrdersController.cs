using MediatR;
using Microsoft.AspNetCore.Mvc;
using static ProductManagement.Application.Commands.OrderCommands.PlaceOrderCommand.PlaceOrderCommand;
using static ProductManagement.Application.Commands.OrderCommands.DeleterCommands.DeleteOrderCommand;
using static ProductManagement.Application.Queries.OrderQueries.GetAllOrders;
using static ProductManagement.Application.Queries.OrderQueries.GetOrder;

namespace ProductManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // PLACE ORDER
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(PlaceOrderCommandRequest request)
        {
            var result = await _mediator.Send(request);
            if (!result.Status) return BadRequest(result);
            return Ok(result);
        }

        // GET ALL ORDERS
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _mediator.Send(new GetAllOrdersQuery());
            if (!result.Status) return NotFound(result);
            return Ok(result);
        }

        // GET ORDER BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var result = await _mediator.Send(new GetOrderQuery(id));
            if (!result.Status) return NotFound(result);
            return Ok(result);
        }

        // DELETE ORDER
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var result = await _mediator.Send(new DeleteOrderRequest(id));
            if (!result.Status) return NotFound(result);
            return Ok(result);
        }
    }
}
