using FluentValidation;


namespace MiniShop.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.ProductId)
    .NotEmpty().WithMessage("Ürün Zorunludur.");

        RuleFor(x => x.Quantity)
.InclusiveBetween(1,100).WithMessage("Sipariş miktarı 1 ile 100 arasında olmalıdır.");

    }
}

