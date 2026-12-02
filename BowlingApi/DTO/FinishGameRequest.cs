namespace BowlingApi.DTO;

public class FinishGameRequest
{
    public Guid? GameId { get; set; }
    public Guid? SessionId { get; set; }
}
