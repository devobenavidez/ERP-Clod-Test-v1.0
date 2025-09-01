using System;
using System.Collections.Generic;

namespace Celuweb.ERPCloud.Products.Infrastructure.Models;

/// <summary>
/// Existencias por producto y almacén
/// </summary>
public partial class ProductStock
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public string WarehouseCode { get; set; } = null!;

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
