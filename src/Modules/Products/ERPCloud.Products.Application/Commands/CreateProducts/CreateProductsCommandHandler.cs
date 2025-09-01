using MediatR;
using Celuweb.ERPCloud.SharedKernel.Interfaces;
using Celuweb.ERPCloud.Products.Domain.Entities;
using Celuweb.ERPCloud.Products.Domain.Abstractions;

namespace Celuweb.ERPCloud.Products.Application.Commands.CreateProducts;

public class CreateProductsCommandHandler : IRequestHandler<CreateProductsCommand, long>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductRepository _repository;

    public CreateProductsCommandHandler(IUnitOfWork unitOfWork, IProductRepository repository)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
    }

    public async Task<long> Handle(CreateProductsCommand request, CancellationToken cancellationToken)
    {
        // TODO: Validate input data if necessary

        // Create new entity
        var entity = Product.Create(request.Sku, request.Name, request.Description, request.IsActive);

        // Add to repository
        await _repository.AddAsync(entity, cancellationToken);

        // Save changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
