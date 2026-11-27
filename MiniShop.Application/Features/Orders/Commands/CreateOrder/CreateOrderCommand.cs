using MediatR;
using MiniShop.Domain.Entities;


namespace MiniShop.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(Guid ProductId, int Quantity) : IRequest<Order>;


