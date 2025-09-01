using Celuweb.ERPCloud.Products.Domain.Entities;

namespace Celuweb.ERPCloud.Products.Domain.Abstractions;

public interface IProductRepository
{
    Task AddAsync(Product entity, CancellationToken cancellationToken = default);
    void Update(Product entity);
    void Delete(Product entity);
}
