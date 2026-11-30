using MediatR;
using MiniShop.Application.Dtos;
using MiniShop.Application.Interfaces;


namespace MiniShop.Application.Features.Orders.Queries.GetOrders;

public class GetOrdersQueryHandler(IOrderRepository orderRepository) : IRequestHandler<GetOrdersQuery, IReadOnlyList<OrderListItemResponse>>
{
    public async Task<IReadOnlyList<OrderListItemResponse>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        return await orderRepository.GetAllAsync(request.Page, request.PageSize, cancellationToken);
    }
}

