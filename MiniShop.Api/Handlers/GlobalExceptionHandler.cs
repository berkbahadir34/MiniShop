using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Application.Exceptions;
using MiniShop.Domain.Exceptions;

namespace MiniShop.Api.Handlers;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        // ① Hata tipine göre durum kodu ve başlık seç
        var (statusCode, title) = exception switch
        {
            NotFoundException => (404, "Kayıt bulunamadı."),
            InsufficientStockException => (409, "Yeterli Stok Yok"),
            DbUpdateConcurrencyException => (409, "Ürün bu sırada başka bir işlemle güncellendi. Lütfen tekrar deneyin."),
            _ => (500, "Beklenmeyen bir hata oluştu.")
        };

        // ② Log yaz: beklenen hatalar Warning, beklenmeyenler Error (+ stack trace)
        if (statusCode == 500)
            logger.LogError(exception, "Beklenmeyen hata. TraceId: {TraceId}", context.TraceIdentifier);
        else
            logger.LogWarning("{Title} {Message}", title, exception.Message);

        // ③ ProblemDetails oluşturup cevaba yaz
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail =  statusCode == 500 ? null : exception.Message /* ✍️ BOŞLUK 2: 500 ise null, değilse exception.Message */,
            Extensions = { ["traceId"] = context.TraceIdentifier }
        }, cancellationToken);

        // ④ "Bu hatayı ben hallettim"
        return true;
    }
}