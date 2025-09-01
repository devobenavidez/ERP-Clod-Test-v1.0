using Microsoft.EntityFrameworkCore;
using Celuweb.ERPCloud.Products.Domain.Entities;
using Celuweb.ERPCloud.Products.Domain.Abstractions;
using Celuweb.ERPCloud.Products.Infrastructure.Persistence;
using InfrastructureProduct = Celuweb.ERPCloud.Products.Infrastructure.Models.Product;

namespace Celuweb.ERPCloud.Products.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repositorio para operaciones CUD (Create, Update, Delete) usando EF Core
/// Implementa mapeo entre entidad de dominio y modelo de infraestructura
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly ProductsExtendedDbContext _context;

    public ProductRepository(ProductsExtendedDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        var model = MapToInfrastructureModel(entity);
        await _context.AddAsync(model, cancellationToken);
        
        // Asignar el ID generado de vuelta a la entidad de dominio
        entity.Id = model.Id;
    }

    public void Update(Product entity)
    {
        var model = MapToInfrastructureModel(entity);
        _context.Update(model);
    }

    public void Delete(Product entity)
    {
        var model = MapToInfrastructureModel(entity);
        _context.Remove(model);
    }

    /// <summary>
    /// Mapea entidad de dominio a modelo de infraestructura
    /// </summary>
    private InfrastructureProduct MapToInfrastructureModel(Product entity)
    {
        return new InfrastructureProduct
        {
            Id = entity.Id,
            Sku = entity.Sku,
            Name = entity.Name,
            Description = entity.Description,
            IsActive = entity.IsActive, // Valor por defecto para nuevas entidades
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
