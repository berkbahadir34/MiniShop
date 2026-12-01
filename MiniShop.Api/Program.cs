using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniShop.Api.Handlers;
using MiniShop.Api.Middlewares;
using MiniShop.Api.Options;
using MiniShop.Api.Workers;
using MiniShop.Application.Behaviors;
using MiniShop.Application.Features.Orders.Commands.CreateOrder;
using MiniShop.Infrastructure.Data;
using Polly;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // "Bu API Bearer token kullanıyor" tanımı → sağ üstte Authorize butonu çıkar
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Login'den aldığın token'ı yapıştır ('Bearer' yazmadan)"
    });

    // "Bütün isteklere bu token'ı ekle"
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});
//builder.Services.AddSingleton<IProductService, InMemoryProductService>();
builder.Services.AddScoped<IProductService, EfProductService>();
builder.Services.AddScoped<IStockReportService, StockReportService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddHostedService<LowStockWorker>();
builder.Services.Configure<StockSettings>(builder.Configuration.GetSection("StockSettings"));
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<CargoSettings>(builder.Configuration.GetSection("CargoSettings"));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<FakeCargoSettings>(builder.Configuration.GetSection("FakeCargoSettings"));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssembly(typeof(CreateOrderCommand).Assembly);
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly);
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
builder.Services.AddHttpClient<ICargoClient, CargoClient>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<CargoSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);   // genel üst sınır; asıl kontrolü aşağıdaki Polly yapıyor
})
.AddResilienceHandler("cargo", (pipeline, context) =>
{
    var settings = context.ServiceProvider.GetRequiredService<IOptions<CargoSettings>>().Value;

    // ① RETRY: geçici hatada (5xx, 408, 429, timeout) en fazla 3 kez tekrar dene
    pipeline.AddRetry(new HttpRetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        BackoffType = DelayBackoffType.Exponential,   // 1 sn, 2 sn, 4 sn...
        Delay = TimeSpan.FromSeconds(1),
        UseJitter = true                               // beklemelere küçük rastgelelik ekle
    });

    // ② CIRCUIT BREAKER: son 30 sn'de en az 4 istek olmuş ve yarısı hata vermişse 15 sn sigortayı at
    pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
    {
        SamplingDuration = TimeSpan.FromSeconds(30),
        MinimumThroughput = 4,
        FailureRatio = 0.5,
        BreakDuration = TimeSpan.FromSeconds(15)
    });

    // ③ TIMEOUT: HER BİR DENEME en fazla ayardaki kadar (3 sn) sürsün
    pipeline.AddTimeout(TimeSpan.FromSeconds(settings.TimeoutSeconds));
});
builder.Services.AddSingleton<ITokenService, TokenService>();
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)   // "Kimlik doğrulama JWT ile yapılacak"
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,                 // Token'ı BİZ mi ürettik?
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,               // Token bu uygulama için mi üretildi?
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,               // Süresi dolmuş mu?
            ClockSkew = TimeSpan.Zero,             // Süre dolunca 1 saniye bile tolerans tanıma

            ValidateIssuerSigningKey = true,       // İmza doğru mu? (EN ÖNEMLİSİ)
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();   // 1. Kimsin? (token'ı oku ve doğrula)
app.UseAuthorization();    // 2. Yetkin var mı? (zaten vardı)

app.MapControllers();

app.Run();
