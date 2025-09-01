using Celuweb.ERPCloud.SharedKernel.Common;

namespace Celuweb.ERPCloud.Products.Domain.Entities;

public class Product : BaseEntity
{
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    private Product() { } // Constructor para EF Core

    public static Product Create(string sku, string name, string description, bool isActive)
    {
        return new Product
        {
            Sku = name,
            Name = name,
            Description = description,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string description)
    {
        Name = name;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}
