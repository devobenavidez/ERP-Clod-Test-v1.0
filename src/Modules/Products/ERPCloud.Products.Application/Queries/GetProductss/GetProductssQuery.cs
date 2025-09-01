using MediatR;
using Celuweb.ERPCloud.Products.Application.DTOs;
using Celuweb.ERPCloud.Products.Application.Interfaces;

namespace Celuweb.ERPCloud.Products.Application.Queries.GetProductss;

public record GetProductssQuery : IRequest<List<ProductsDto>>;

public class GetProductssHandler : IRequestHandler<GetProductssQuery, List<ProductsDto>>
{
    private readonly IProductReadRepository _readRepository;

    public GetProductssHandler(IProductReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<List<ProductsDto>> Handle(GetProductssQuery request, CancellationToken cancellationToken)
    {
        var result = await _readRepository.GetAllAsync(cancellationToken);
        
        if (result == null || !result.Any())
            return new List<ProductsDto>();
            
        // Ahora retorna DTOs directamente, no hay mapeo necesario
        return result.ToList();
    }
}
