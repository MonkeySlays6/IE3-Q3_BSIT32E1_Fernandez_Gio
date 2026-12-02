using BowlingApi.Data;
using Microsoft.EntityFrameworkCore;
namespace BowlingApi.Repositories;
public sealed class PlayerRepository(BowlingDbContext db) : IPlayerRepository
{
    public Task<Player?> GetAsync(Guid id, CancellationToken ct) => db.Players.SingleOrDefaultAsync(x => x.PlayerId == id, ct);
}
