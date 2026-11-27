using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Application.Dtos;
using MiniShop.Application.Features.Orders.Commands.CreateOrder;
using MiniShop.Domain.Entities;

namespace MiniShop.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController(IOrderService orderService, IMediator mediator) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<Order>> Create(CreateOrderRequest request, CancellationToken ct)
        {
            var order = await mediator.Send(new CreateOrderCommand(request.ProductId, request.Quantity), ct);
            return Created($"/api/orders/{order.Id}", order);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var orders = await orderService.GetAllAsync(ct);
            return Ok(orders);
        }
    }
}
