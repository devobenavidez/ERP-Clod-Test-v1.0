using System;
using System.Collections.Generic;

namespace Celuweb.ERPCloud.Products.Infrastructure.Models;

/// <summary>
/// Productos vendibles
/// </summary>
public partial class Product
{
    public long Id { get; set; }

    public string Sku { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();

    public virtual ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
