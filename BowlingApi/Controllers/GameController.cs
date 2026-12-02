using BowlingApi.DTO;
using BowlingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BowlingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GameController(IGameService games) : ControllerBase
{
    [HttpPost("start")]
    public async Task<ActionResult<StartGameResponse>> Start(RegisterPlayersRequest request, CancellationToken ct)
    {
        try
        {
            var result = await games.StartAsync(request, ct);
            return CreatedAtAction(nameof(Scoreboard), new { gameId = result.GameId }, result);
        }
        catch (GameException ex) { return Problem(statusCode: ex.StatusCode, detail: ex.Message); }
    }

    [HttpPost("turn")]
    public Task<ActionResult<ScoreboardResponseDto>> Turn(RecordTurnRequest request, CancellationToken ct) => Execute(() => games.RecordTurnAsync(request, ct));

    [HttpGet("scoreboard")]
    public Task<ActionResult<ScoreboardResponseDto>> Scoreboard([FromQuery] Guid? gameId, [FromQuery] Guid? sessionId, CancellationToken ct) => Execute(() => games.GetScoreboardAsync(gameId, sessionId, ct));

    [HttpPost("finish")]
    public Task<ActionResult<ScoreboardResponseDto>> Finish(FinishGameRequest request, CancellationToken ct) => Execute(() => games.FinishAsync(request, ct));

    private async Task<ActionResult<ScoreboardResponseDto>> Execute(Func<Task<ScoreboardResponseDto>> action)
    {
        try { return Ok(await action()); }
        catch (GameException ex) { return Problem(statusCode: ex.StatusCode, detail: ex.Message); }
    }
}
