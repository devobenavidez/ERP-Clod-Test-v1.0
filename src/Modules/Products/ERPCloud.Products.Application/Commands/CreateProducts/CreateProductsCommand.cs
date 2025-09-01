using MediatR;

namespace Celuweb.ERPCloud.Products.Application.Commands.CreateProducts;

public record CreateProductsCommand(
    string Sku,
    string Name,
    string Description,
    bool IsActive = true
) : IRequest<long>;
