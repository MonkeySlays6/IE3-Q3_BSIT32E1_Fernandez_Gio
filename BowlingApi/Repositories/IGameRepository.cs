using BowlingApi.Data;
namespace BowlingApi.Repositories;
public interface IGameRepository { Task<GameSession?> GetAsync(Guid id, CancellationToken ct); Task AddAsync(GameSession game, CancellationToken ct); }
