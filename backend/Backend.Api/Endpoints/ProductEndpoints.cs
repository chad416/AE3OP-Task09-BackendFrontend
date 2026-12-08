using Backend.Api.Models;
using Backend.Api.Services;

namespace Backend.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("/api/products").WithTags("Products");
        group.MapGet("/", async (IProductService service, CancellationToken token) => Results.Ok(await service.GetAllAsync(token)));
        group.MapGet("/{id:int}", async (int id, IProductService service, CancellationToken token) =>
        {
            Product? product = await service.GetByIdAsync(id, token);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });
        group.MapGet("/search", async (string query, IProductService service, CancellationToken token) =>
            string.IsNullOrWhiteSpace(query) ? Results.BadRequest("The search term is required.") : Results.Ok(await service.SearchAsync(query, token)));
        group.MapPost("/", async (Product product, IProductService service, CancellationToken token) =>
        {
            Dictionary<string, string[]> errors = Validate(product);
            if (errors.Count > 0) return Results.ValidationProblem(errors);
            Product created = await service.AddAsync(product, token);
            return Results.Created($"/api/products/{created.ProductID}", created);
        });
        group.MapPut("/{id:int}", async (int id, Product product, IProductService service, CancellationToken token) =>
        {
            Dictionary<string, string[]> errors = Validate(product);
            if (errors.Count > 0) return Results.ValidationProblem(errors);
            Product? updated = await service.UpdateAsync(id, product, token);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        });
        group.MapDelete("/{id:int}", async (int id, IProductService service, CancellationToken token) =>
            await service.DeleteAsync(id, token) ? Results.NoContent() : Results.NotFound());
        return endpoints;
    }

    private static Dictionary<string, string[]> Validate(Product product)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(product.ProductName)) errors[nameof(Product.ProductName)] = ["Product name is required."];
        if (string.IsNullOrWhiteSpace(product.Category)) errors[nameof(Product.Category)] = ["Category is required."];
        if (product.UnitPrice < 0) errors[nameof(Product.UnitPrice)] = ["Unit price cannot be negative."];
        if (product.UnitsInStock < 0) errors[nameof(Product.UnitsInStock)] = ["Units in stock cannot be negative."];
        return errors;
    }
}
