namespace BowlingApi.Services;
public interface IScoringService { void ValidateScoreText(int frameNumber, string scoreText); int CalculateTotal(IEnumerable<string> scoreTexts); }
