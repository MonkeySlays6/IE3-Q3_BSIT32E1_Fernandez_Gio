using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Data;

public sealed class BowlingDbContext(DbContextOptions<BowlingDbContext> options) : DbContext(options)
{
    public DbSet<GameSession> GameSessions => Set<GameSession>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Turn> Turns => Set<Turn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameSession>(entity =>
        {
            entity.HasKey(x => x.GameSessionId);
            entity.Property(x => x.Status).HasMaxLength(20).IsRequired();
            entity.HasMany(x => x.Players).WithOne(x => x.GameSession).HasForeignKey(x => x.GameSessionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(x => x.Turns).WithOne().HasForeignKey(x => x.GameSessionId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(x => x.PlayerId);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => new { x.GameSessionId, x.TurnOrder }).IsUnique();
        });
        modelBuilder.Entity<Turn>(entity =>
        {
            entity.HasKey(x => new { x.GameSessionId, x.PlayerId, x.TurnId });
            entity.Property(x => x.TurnId).HasMaxLength(3).IsRequired();
            entity.Property(x => x.ScoreText).HasMaxLength(12).IsRequired();
            entity.HasIndex(x => new { x.GameSessionId, x.PlayerId, x.TurnNumber }).IsUnique();
            entity.HasOne(x => x.Player).WithMany(x => x.Turns).HasForeignKey(x => new { x.PlayerId }).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
