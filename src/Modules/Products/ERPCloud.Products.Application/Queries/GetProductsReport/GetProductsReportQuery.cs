using MediatR;
using Celuweb.ERPCloud.Products.Application.DTOs.Reports;
using Celuweb.ERPCloud.Products.Application.Interfaces;

namespace Celuweb.ERPCloud.Products.Application.Queries.GetProductsReport;

public record GetProductsReportQuery : IRequest<IEnumerable<ProductReportDto>>;

public class GetProductsReportHandler : IRequestHandler<GetProductsReportQuery, IEnumerable<ProductReportDto>>
{
    private readonly IProductReadRepository _readRepository;

    public GetProductsReportHandler(IProductReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<IEnumerable<ProductReportDto>> Handle(GetProductsReportQuery request, CancellationToken cancellationToken)
    {
        // Ahora retorna DTOs directamente, no hay mapeo necesario
        return await _readRepository.GetBasicReportAsync(cancellationToken);
    }
}
