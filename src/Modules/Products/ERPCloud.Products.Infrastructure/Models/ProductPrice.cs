using System;
using System.Collections.Generic;

namespace Celuweb.ERPCloud.Products.Infrastructure.Models;

/// <summary>
/// Histórico de precios por producto
/// </summary>
public partial class ProductPrice
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
