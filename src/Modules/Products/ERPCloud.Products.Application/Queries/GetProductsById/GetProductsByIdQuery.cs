using MediatR;
using Celuweb.ERPCloud.Products.Application.DTOs;
using Celuweb.ERPCloud.Products.Application.Interfaces;

namespace Celuweb.ERPCloud.Products.Application.Queries.GetProductsById;

public record GetProductsByIdQuery(long Id) : IRequest<ProductsDto?>;

public class GetProductsByIdHandler : IRequestHandler<GetProductsByIdQuery, ProductsDto?>
{
    private readonly IProductReadRepository _readRepository;

    public GetProductsByIdHandler(IProductReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<ProductsDto?> Handle(GetProductsByIdQuery request, CancellationToken cancellationToken)
    {
        // Ahora retorna DTO directamente, no hay mapeo necesario
        return await _readRepository.GetByIdAsync(request.Id, cancellationToken);
    }
}
