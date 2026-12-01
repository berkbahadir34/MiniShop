using FluentValidation;
using MediatR;

namespace MiniShop.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // 1. Bu request için hiç validator yoksa: doğrudan next()'i çağır ve sonucunu döndür.
        // 1. Validator yoksa doğrudan handler'a geç
        if (!validators.Any())
            return await next();

        // 2. Doğrulanacak nesneyi sarmala
        var context = new ValidationContext<TRequest>(request);

        // 3. Tüm validator'ları paralel çalıştır, sonuçları sakla
        var results = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // 4. Bütün hataları tek düz listede topla
        var failures = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        // 5. Hata varsa durdur, yoksa handler'a devam et
        if (failures.Count > 0)
            throw new ValidationException(failures);

        return await next();
    }
}