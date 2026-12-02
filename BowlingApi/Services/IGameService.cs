using BowlingApi.DTO;
namespace BowlingApi.Services;
public interface IGameService
{
    Task<StartGameResponse> StartAsync(RegisterPlayersRequest request, CancellationToken ct);
    Task<ScoreboardResponseDto> RecordTurnAsync(RecordTurnRequest request, CancellationToken ct);
    Task<ScoreboardResponseDto> GetScoreboardAsync(Guid? gameId, Guid? sessionId, CancellationToken ct);
    Task<ScoreboardResponseDto> FinishAsync(FinishGameRequest request, CancellationToken ct);
}
