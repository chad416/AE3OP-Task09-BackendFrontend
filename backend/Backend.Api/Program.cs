using Backend.Api.Data;
using Backend.Api.Endpoints;
using Backend.Api.Models;
using Backend.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string? connectionString = builder.Configuration.GetConnectionString("AzureSql");
if (string.IsNullOrWhiteSpace(connectionString))
    builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("Products"));
else
    builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IProductService, ProductService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    using IServiceScope scope = app.Services.CreateScope();
    AppDbContext database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    database.Products.AddRange(
        new Product { ProductName = "Laptop", Category = "Electronics", UnitPrice = 1200m, UnitsInStock = 10 },
        new Product { ProductName = "Mouse", Category = "Accessories", UnitPrice = 29.99m, UnitsInStock = 50 });
    database.SaveChanges();
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapProductEndpoints();
app.Run();

public partial class Program;
