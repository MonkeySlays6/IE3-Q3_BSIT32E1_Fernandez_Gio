using BowlingApi.Data;
using Microsoft.EntityFrameworkCore.Storage;
namespace BowlingApi.Repositories;
public sealed class UnitOfWork(BowlingDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct) => new Transaction(await db.Database.BeginTransactionAsync(ct));
    private sealed class Transaction(IDbContextTransaction transaction) : ITransaction
    {
        public Task CommitAsync(CancellationToken ct) => transaction.CommitAsync(ct);
        public void Dispose() => transaction.Dispose();
    }
}
