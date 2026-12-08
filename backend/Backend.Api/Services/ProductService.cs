using Backend.Api.Data;
using Backend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.Services;

public sealed class ProductService(AppDbContext context) : IProductService
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Products.AsNoTracking().OrderBy(product => product.ProductName).ToListAsync(cancellationToken);

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Products.AsNoTracking().SingleOrDefaultAsync(product => product.ProductID == id, cancellationToken);

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        product.ProductID = 0;
        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Product? product = await context.Products.FindAsync([id], cancellationToken);
        if (product is null) return false;
        context.Products.Remove(product);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Product?> UpdateAsync(int id, Product product, CancellationToken cancellationToken = default)
    {
        Product? existing = await context.Products.FindAsync([id], cancellationToken);
        if (existing is null) return null;
        existing.ProductName = product.ProductName;
        existing.Category = product.Category;
        existing.UnitPrice = product.UnitPrice;
        existing.UnitsInStock = product.UnitsInStock;
        existing.Discontinued = product.Discontinued;
        await context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        string normalizedTerm = term.Trim().ToLower();
        return await context.Products.AsNoTracking()
            .Where(product => product.ProductName.ToLower().Contains(normalizedTerm) || product.Category.ToLower().Contains(normalizedTerm))
            .OrderBy(product => product.ProductName)
            .ToListAsync(cancellationToken);
    }
}
