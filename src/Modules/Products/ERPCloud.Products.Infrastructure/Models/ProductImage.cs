using System;
using System.Collections.Generic;

namespace Celuweb.ERPCloud.Products.Infrastructure.Models;

public partial class ProductImage
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public string Url { get; set; } = null!;

    public string? AltText { get; set; }

    public bool IsMain { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
