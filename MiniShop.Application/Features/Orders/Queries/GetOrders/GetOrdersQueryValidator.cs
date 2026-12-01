
using FluentValidation;

namespace MiniShop.Application.Features.Orders.Queries.GetOrders;

public class GetOrdersQueryValidator : AbstractValidator<GetOrdersQuery>
{
    public GetOrdersQueryValidator()
    {
        RuleFor(x => x.Page)
  .GreaterThanOrEqualTo(1).WithMessage("Sayfa Sayısı minimum 1 olmalıdır.");

        RuleFor(x => x.PageSize)
.InclusiveBetween(1, 100).WithMessage("Sayfadaki sipariş sayısı 1 ile 100 arasında olmalıdır.");
    }
}

