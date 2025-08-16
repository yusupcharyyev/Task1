using Microsoft.EntityFrameworkCore;
using Task1.Data;
using Task1.Entities.Products;
using Task1.Products;
using Task1.Services.Products;
using Task1.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger/OpenAPI için
builder.Services.AddOpenApi();

// Global exception için
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Eðer veritabaný kullanýlmayacaksa
    //options.UseInMemoryDatabase("InMemoryDb");

    // Veritabaný baðlantýsý için
    var cs = builder.Configuration.GetConnectionString("Default");
    options.UseSqlServer(cs);
});

// DI konfigürasyonu
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IProductService, ProductService>();

var app = builder.Build();

// Global hata yakalama middleware'i
app.UseExceptionHandler();

app.MapOpenApi();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/openapi/v1.json", "Task1 API v1");
});

app.UseHttpsRedirection();

// Kök URL'yi Swagger UI'a yönlendir
//app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapControllers();

app.Run();
