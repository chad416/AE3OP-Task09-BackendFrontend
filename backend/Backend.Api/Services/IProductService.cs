using Backend.Api.Models;

namespace Backend.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Product?> UpdateAsync(int id, Product product, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> SearchAsync(string term, CancellationToken cancellationToken = default);
}
