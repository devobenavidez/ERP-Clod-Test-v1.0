namespace Celuweb.ERPCloud.Products.Infrastructure.Persistence.Queries;

/// <summary>
/// Consultas SQL para operaciones de lectura de s usando Dapper
/// </summary>
public static class ProductQueries
{
    public const string GetById = @"
        SELECT 
            Id,
            Name,
            Description,
            IsActive,
            CreatedAt,
            UpdatedAt
        FROM products.Products 
        WHERE Id = @Id AND IsDeleted = false";

    public const string GetAll = @"
        SELECT 
            Id,
            Name,
            Description,
            IsActive,
            CreatedAt,
            UpdatedAt
        FROM products.Products 
        WHERE IsDeleted = false
        ORDER BY Name";

    public const string GetByFilter = @"
        SELECT 
            Id,
            Name,
            Description,
            IsActive,
            CreatedAt,
            UpdatedAt
        FROM products.Products 
        WHERE IsDeleted = false
        AND (@SearchTerm IS NULL OR 
             Name ILIKE @SearchTerm OR 
             Description ILIKE @SearchTerm)
        AND (@IsActive IS NULL OR IsActive = @IsActive)
        AND (@CreatedFrom IS NULL OR CreatedAt >= @CreatedFrom)
        AND (@CreatedTo IS NULL OR CreatedAt <= @CreatedTo)
        ORDER BY 
            CASE 
                WHEN @SortBy = 'Name' AND @SortDescending = false THEN Name
                WHEN @SortBy = 'Name' AND @SortDescending = true THEN Name
                WHEN @SortBy = 'CreatedAt' AND @SortDescending = false THEN CreatedAt::text
                WHEN @SortBy = 'Name' AND @SortDescending = true THEN CreatedAt::text
                ELSE Name
            END
        LIMIT @PageSize OFFSET @Offset";

    public const string Exists = @"
        SELECT COUNT(1) 
        FROM products.Products 
        WHERE Id = @Id AND IsDeleted = false";

    public const string Count = @"
        SELECT COUNT(1) 
        FROM products.Products 
        WHERE IsDeleted = false";
}
