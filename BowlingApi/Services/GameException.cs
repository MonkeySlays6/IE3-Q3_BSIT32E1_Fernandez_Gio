namespace BowlingApi.Services;
public sealed class GameException(int statusCode, string message) : Exception(message) { public int StatusCode { get; } = statusCode; }
