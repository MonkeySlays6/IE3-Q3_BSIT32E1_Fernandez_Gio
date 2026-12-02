namespace BowlingApi.Repositories;
public interface ITransaction : IDisposable { Task CommitAsync(CancellationToken ct); }
public interface IUnitOfWork { Task<int> SaveChangesAsync(CancellationToken ct); Task<ITransaction> BeginTransactionAsync(CancellationToken ct); }
