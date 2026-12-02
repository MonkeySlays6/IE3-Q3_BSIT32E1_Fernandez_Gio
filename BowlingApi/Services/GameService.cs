using BowlingApi.Data;
using BowlingApi.DTO;
using BowlingApi.Repositories;

namespace BowlingApi.Services;

public sealed class GameService(IGameRepository games, ITurnRepository turns, IUnitOfWork unitOfWork, IScoringService scoring) : IGameService
{
    public async Task<StartGameResponse> StartAsync(RegisterPlayersRequest request, CancellationToken ct)
    {
        var names = request.Players?.Select(x => x?.Trim() ?? string.Empty).ToArray() ?? [];
        if (names.Length is < 2 or > 6 || names.Any(string.IsNullOrWhiteSpace) || names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Length)
            throw new GameException(400, "Provide 2 to 6 unique, non-empty player names.");
        var game = new GameSession { GameSessionId = Guid.NewGuid() };
        foreach (var (name, index) in names.OrderBy(_ => Random.Shared.Next()).Select((n, i) => (n, i)))
        {
            var player = new Player { PlayerId = Guid.NewGuid(), GameSessionId = game.GameSessionId, Name = name, TurnOrder = index + 1 };
            for (var frame = 1; frame <= 10; frame++) player.Turns.Add(new Turn { GameSessionId = game.GameSessionId, PlayerId = player.PlayerId, TurnId = $"F{frame}", TurnNumber = frame, ScoreText = " " });
            game.Players.Add(player);
        }
        using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        await games.AddAsync(game, ct); await unitOfWork.SaveChangesAsync(ct); await transaction.CommitAsync(ct);
        return new StartGameResponse { GameId = game.GameSessionId, SessionId = game.GameSessionId, Status = game.Status, Players = game.Players.OrderBy(x => x.TurnOrder).Select(ToPlayer).ToList() };
    }

    public async Task<ScoreboardResponseDto> RecordTurnAsync(RecordTurnRequest request, CancellationToken ct)
    {
        var gameId = ResolveId(request.GameId, request.SessionId);
        if (request.PlayerId == Guid.Empty || string.IsNullOrWhiteSpace(request.TurnId)) throw new GameException(400, "Player id and turn id are required.");
        if (!TryFrame(request.TurnId, out var frame)) throw new GameException(400, "Turn id must be F1 through F10.");
        var game = await RequireGame(gameId, ct);
        if (game.Status == "Completed") throw new GameException(409, "This game has finished.");
        var player = game.Players.SingleOrDefault(x => x.PlayerId == request.PlayerId) ?? throw new GameException(404, "Player was not found in this game.");
        var turn = await turns.GetAsync(gameId, player.PlayerId, frame, ct) ?? throw new GameException(404, "Turn was not found.");
        if (!string.IsNullOrWhiteSpace(turn.ScoreText)) throw new GameException(409, "This turn has already been recorded.");
        if (player.Turns.Any(x => x.TurnNumber < frame && string.IsNullOrWhiteSpace(x.ScoreText))) throw new GameException(409, "Turns must be submitted in order.");
        scoring.ValidateScoreText(frame, request.ScoreText);
        using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        turn.ScoreText = request.ScoreText; await unitOfWork.SaveChangesAsync(ct); await transaction.CommitAsync(ct);
        return ToScoreboard(game);
    }

    public async Task<ScoreboardResponseDto> GetScoreboardAsync(Guid? gameId, Guid? sessionId, CancellationToken ct) => ToScoreboard(await RequireGame(ResolveId(gameId, sessionId), ct));

    public async Task<ScoreboardResponseDto> FinishAsync(FinishGameRequest request, CancellationToken ct)
    {
        var game = await RequireGame(ResolveId(request.GameId, request.SessionId), ct);
        if (game.Players.Any(p => p.Turns.Any(t => string.IsNullOrWhiteSpace(t.ScoreText)))) throw new GameException(409, "All players must complete ten frames before finishing.");
        using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        game.Status = "Completed"; await unitOfWork.SaveChangesAsync(ct); await transaction.CommitAsync(ct);
        return ToScoreboard(game);
    }

    private async Task<GameSession> RequireGame(Guid id, CancellationToken ct) => await games.GetAsync(id, ct) ?? throw new GameException(404, "Game was not found.");
    private static Guid ResolveId(Guid? gameId, Guid? sessionId)
    {
        var a = gameId is { } g && g != Guid.Empty; var b = sessionId is { } s && s != Guid.Empty;
        if (a == b) throw new GameException(400, "Supply exactly one non-empty gameId or sessionId.");
        return a ? gameId!.Value : sessionId!.Value;
    }
    private static bool TryFrame(string id, out int frame)
    {
        frame = 0;
        return id.Length >= 2 && id[0] == 'F' && int.TryParse(id[1..], out frame) && frame is >= 1 and <= 10 && id == $"F{frame}";
    }
    private static PlayerDto ToPlayer(Player p) => new() { PlayerId = p.PlayerId, Name = p.Name, TurnOrder = p.TurnOrder };
    private ScoreboardResponseDto ToScoreboard(GameSession game) => new()
    {
        GameId = game.GameSessionId, SessionId = game.GameSessionId, Status = game.Status,
        Players = game.Players.OrderBy(p => p.TurnOrder).Select(p => new ScoreboardPlayerDto
        {
            PlayerId = p.PlayerId, PlayerName = p.Name, TurnOrder = p.TurnOrder,
            TotalScore = scoring.CalculateTotal(p.Turns.OrderBy(t => t.TurnNumber).Select(t => t.ScoreText)),
            Turns = p.Turns.OrderBy(t => t.TurnNumber).Select(t => new TurnDto { TurnId = t.TurnId, TurnNumber = t.TurnNumber, ScoreText = string.IsNullOrWhiteSpace(t.ScoreText) ? " " : t.ScoreText }).ToList()
        }).ToList()
    };
}
