using MediatR;
using MiniShop.Application.Dtos;


namespace MiniShop.Application.Features.Orders.Queries.GetOrders;

public record GetOrdersQuery(int Page = 1, int PageSize = 20) : IRequest<IReadOnlyList<OrderListItemResponse>>;

