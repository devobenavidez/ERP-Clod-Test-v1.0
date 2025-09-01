using System.Data;
using Dapper;
using Celuweb.ERPCloud.Products.Application.Interfaces;
using Celuweb.ERPCloud.Products.Application.DTOs;
using Celuweb.ERPCloud.Products.Application.DTOs.Reports;
using Celuweb.ERPCloud.Products.Infrastructure.Persistence.Queries;
using Celuweb.ERPCloud.SharedKernel.Interfaces;

namespace Celuweb.ERPCloud.Products.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repositorio de lectura para s usando Dapper
/// Implementa la interfaz de Application para mantener Domain limpio
/// Incluye consultas bÃ¡sicas y reportes en un solo repositorio
/// </summary>
public class ProductReadRepository : IProductReadRepository
{
    private readonly IDapperConnectionFactory _connectionFactory;

    public ProductReadRepository(IDapperConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<ProductsDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        const string sql = @"select id, name, description, is_active as IsActive, created_at as CreatedAt from public.products where id = @Id;";
        using var connection = await _connectionFactory.CreateConnectionAsync();
        var product = await connection.QueryFirstOrDefaultAsync<ProductsDto>(sql, new { Id = id });
        return product;
    }

    public async Task<IEnumerable<ProductsDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar con Dapper cuando tengas la base de datos
        // Por ahora retornar datos hardcodeados para pruebas

        await Task.Delay(100, cancellationToken); // Simular operaciÃ³n async

        return new List<ProductsDto>
        {
            new ProductsDto
            {
                Id = 1L,
                Name = "Producto de Prueba 1",
                Description = "DescripciÃ³n del producto de prueba 1",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new ProductsDto
            {
                Id = 2L,
                Name = "Producto de Prueba 2",
                Description = "DescripciÃ³n del producto de prueba 2",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            }
        };
    }

    public async Task<IEnumerable<ProductsDto>> GetByFilterAsync(object filter, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar filtros cuando tengas la base de datos
        // Por ahora retornar el mismo resultado que GetAllAsync
        return await GetAllAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(long id, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar con Dapper cuando tengas la base de datos
        // Por ahora retornar datos hardcodeados para pruebas
        await Task.Delay(100, cancellationToken); // Simular operaciÃ³n async
        return id == 1 || id == 2; // Solo existen los IDs 1 y 2
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar con Dapper cuando tengas la base de datos
        // Por ahora retornar datos hardcodeados para pruebas
        await Task.Delay(100, cancellationToken); // Simular operaciÃ³n async
        return 2; // Solo tenemos 2 productos de prueba
    }

    public async Task<IEnumerable<ProductReportDto>> GetBasicReportAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Implementar con Dapper cuando tengas la base de datos
        // Por ahora retornar datos hardcodeados para pruebas

        await Task.Delay(100, cancellationToken); // Simular operaciÃ³n async

        return new List<ProductReportDto>
        {
            new ProductReportDto
            {
                Id = 1L,
                Name = "Producto de Prueba 1",
                Description = "DescripciÃ³n del producto de prueba 1",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
                Status = "Activo",
                Category = "ElectrÃ³nicos",
                Price = 99.99m,
                Stock = 50
            },
            new ProductReportDto
            {
                Id = 2L,
                Name = "Producto de Prueba 2",
                Description = "DescripciÃ³n del producto de prueba 2",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-3),
                Status = "Activo",
                Category = "Ropa",
                Price = 45.50m,
                Stock = 25
            },
            new ProductReportDto
            {
                Id = 3L,
                Name = "Producto de Prueba 3",
                Description = "DescripciÃ³n del producto de prueba 3",
                IsActive = false,
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                Status = "Inactivo",
                Category = "Hogar",
                Price = 75.00m,
                Stock = 0
            }
        };
    }

    public async Task<IEnumerable<ProductReportDto>> GetFilteredReportAsync(object filter, CancellationToken cancellationToken = default)
    {
        // TODO: Implementar filtros cuando tengas la base de datos
        // Por ahora retornar el reporte bÃ¡sico
        return await GetBasicReportAsync(cancellationToken);
    }
}
