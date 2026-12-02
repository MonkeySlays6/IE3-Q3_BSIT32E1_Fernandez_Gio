using BowlingApi.Data;
using Microsoft.EntityFrameworkCore;
namespace BowlingApi.Repositories;
public sealed class GameRepository(BowlingDbContext db) : IGameRepository
{
    public Task<GameSession?> GetAsync(Guid id, CancellationToken ct) => db.GameSessions.Include(x => x.Players).ThenInclude(x => x.Turns).SingleOrDefaultAsync(x => x.GameSessionId == id, ct);
    public Task AddAsync(GameSession game, CancellationToken ct) => db.GameSessions.AddAsync(game, ct).AsTask();
}
