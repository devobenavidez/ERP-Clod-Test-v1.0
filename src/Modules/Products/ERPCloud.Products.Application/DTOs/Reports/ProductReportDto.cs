namespace Celuweb.ERPCloud.Products.Application.DTOs.Reports;

/// <summary>
/// DTO para reportes de s
/// Ejemplo: Reporte bÃ¡sico con datos hardcodeados para pruebas
/// </summary>
public class ProductReportDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Campos adicionales para reportes (ejemplo)
    public string Status { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
