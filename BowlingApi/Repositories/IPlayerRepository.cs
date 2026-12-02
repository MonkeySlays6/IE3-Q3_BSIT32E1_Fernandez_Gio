using BowlingApi.Data;
namespace BowlingApi.Repositories;
public interface IPlayerRepository { Task<Player?> GetAsync(Guid id, CancellationToken ct); }
