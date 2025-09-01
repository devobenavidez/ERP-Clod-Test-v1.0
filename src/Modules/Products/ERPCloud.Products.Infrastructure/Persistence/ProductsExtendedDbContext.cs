using Celuweb.ERPCloud.Products.Infrastructure.Models;
using Celuweb.ERPCloud.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Celuweb.ERPCloud.Products.Infrastructure.Persistence;

/// <summary>
/// DbContext extendido que hereda del DbContext generado por scaffold
/// e implementa la lÃ³gica de UnitOfWork para transacciones
/// </summary>
public class ProductsExtendedDbContext : ProductsDbContext, IUnitOfWork
{
    private IDbContextTransaction? _currentTransaction;

    public ProductsExtendedDbContext(DbContextOptions<ProductsDbContext> options) : base(options)
    {
    }

    public async Task BeginTransactionAsync()
    {
        if (_currentTransaction is not null)
            return;

        _currentTransaction = await Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_currentTransaction is not null)
            {
                await _currentTransaction.CommitAsync();
            }
        }
        finally
        {
            if (_currentTransaction is not null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        try
        {
            if (_currentTransaction is not null)
            {
                await _currentTransaction.RollbackAsync();
            }
        }
        finally
        {
            if (_currentTransaction is not null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }
}
