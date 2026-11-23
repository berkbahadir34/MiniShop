

using Microsoft.EntityFrameworkCore.Storage;
using MiniShop.Application.Interfaces;
using MiniShop.Infrastructure.Data;


namespace MiniShop.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private IDbContextTransaction? _tx;

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        _tx = await db.Database.BeginTransactionAsync(ct);
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_tx is not null)
            await _tx.CommitAsync(ct);
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_tx is not null)
            await _tx.RollbackAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await db.SaveChangesAsync(ct);
    }
}

