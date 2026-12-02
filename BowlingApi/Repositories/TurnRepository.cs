using BowlingApi.Data;
using Microsoft.EntityFrameworkCore;
namespace BowlingApi.Repositories;
public sealed class TurnRepository(BowlingDbContext db) : ITurnRepository
{
    public Task<Turn?> GetAsync(Guid gameId, Guid playerId, int turnNumber, CancellationToken ct) => db.Turns.SingleOrDefaultAsync(x => x.GameSessionId == gameId && x.PlayerId == playerId && x.TurnNumber == turnNumber, ct);
}
