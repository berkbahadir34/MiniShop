using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Application.Dtos;
using MiniShop.Application.Features.Orders.Commands.CreateOrder;
using MiniShop.Application.Features.Orders.Queries.GetOrders;
using MiniShop.Domain.Entities;

namespace MiniShop.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController(IMediator mediator) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<Order>> Create(CreateOrderRequest request, CancellationToken ct)
        {
            var order = await mediator.Send(new CreateOrderCommand(request.ProductId, request.Quantity), ct);
            return Created($"/api/orders/{order.Id}", order);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            var orders = await mediator.Send(new GetOrdersQuery(page, pageSize),ct);
            return Ok(orders);
        }
    }
}
