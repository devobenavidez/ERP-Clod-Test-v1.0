using Celuweb.ERPCloud.Products.Application.DTOs;
using Celuweb.ERPCloud.Products.Application.DTOs.Reports;

namespace Celuweb.ERPCloud.Products.Application.Interfaces;

/// <summary>
/// Interface para operaciones de solo lectura de s usando Dapper
/// Incluye consultas bÃ¡sicas y reportes en un solo repositorio
/// Retorna DTOs directamente para evitar violar DDD
/// </summary>
public interface IProductReadRepository
{
    /// <summary>
    /// Obtiene un  por su ID
    /// </summary>
    Task<ProductsDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene todos los s
    /// </summary>
    Task<IEnumerable<ProductsDto>> GetAllAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene s por filtro
    /// </summary>
    Task<IEnumerable<ProductsDto>> GetByFilterAsync(object filter, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Verifica si existe un  con el ID especificado
    /// </summary>
    Task<bool> ExistsAsync(long id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Cuenta el total de s
    /// </summary>
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Reporte bÃ¡sico de s con datos hardcodeados para pruebas
    /// </summary>
    Task<IEnumerable<ProductReportDto>> GetBasicReportAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Reporte de s con filtros
    /// </summary>
    Task<IEnumerable<ProductReportDto>> GetFilteredReportAsync(object filter, CancellationToken cancellationToken = default);
}
