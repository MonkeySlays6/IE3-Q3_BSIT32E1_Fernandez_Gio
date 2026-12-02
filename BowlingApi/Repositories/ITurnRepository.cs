using BowlingApi.Data;
namespace BowlingApi.Repositories;
public interface ITurnRepository { Task<Turn?> GetAsync(Guid gameId, Guid playerId, int turnNumber, CancellationToken ct); }
