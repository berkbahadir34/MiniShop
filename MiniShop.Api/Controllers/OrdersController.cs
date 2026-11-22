using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Application.Dtos;
using MiniShop.Domain.Entities;
using MiniShop.Api.Services;

namespace MiniShop.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController(IOrderService orderService) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<Order>> Create(CreateOrderRequest request, CancellationToken ct)
        {
            var order = await orderService.CreateAsync(request, ct);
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
