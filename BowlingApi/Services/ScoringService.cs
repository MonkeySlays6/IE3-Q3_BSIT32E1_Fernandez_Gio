namespace BowlingApi.Services;

public sealed class ScoringService : IScoringService
{
    public void ValidateScoreText(int frame, string text)
    {
        if (frame is < 1 or > 10 || string.IsNullOrWhiteSpace(text)) throw new GameException(400, "A completed frame needs a score.");
        var tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (string.Join(' ', tokens) != text) throw new GameException(400, "Score text must use canonical spacing.");
        var rolls = Parse(tokens, frame == 10);
        if (frame < 10)
        {
            if (rolls.Count == 1 && rolls[0] == 10) return;
            if (rolls.Count != 2 || rolls[0] == 10 || rolls[0] + rolls[1] > 10) throw new GameException(400, "Invalid frame score.");
            return;
        }
        if (rolls.Count == 2 && rolls[0] + rolls[1] < 10) return;
        if (rolls.Count != 3 || rolls[0] + rolls[1] < 10) throw new GameException(400, "Invalid final-frame score.");
    }

    public int CalculateTotal(IEnumerable<string> scoreTexts)
    {
        var frames = scoreTexts.Select((text, i) => string.IsNullOrWhiteSpace(text) ? null : Parse(text.Split(' '), i == 9)).ToList();
        var allRolls = frames.Where(x => x != null).SelectMany(x => x!).ToList();
        var total = 0; var offset = 0;
        for (var i = 0; i < 10 && i < frames.Count; i++)
        {
            var f = frames[i]; if (f == null) break;
            if (i == 9) { total += f.Sum(); break; }
            if (f.Count == 1) { if (offset + 2 >= allRolls.Count) break; total += 10 + allRolls[offset + 1] + allRolls[offset + 2]; offset++; }
            else { total += f.Sum(); if (f.Sum() == 10) { if (offset + 2 >= allRolls.Count) break; total += allRolls[offset + 2]; } offset += 2; }
        }
        return total;
    }

    private static List<int> Parse(string[] tokens, bool finalFrame)
    {
        var rolls = new List<int>();
        for (var i = 0; i < tokens.Length; i++)
        {
            var token = tokens[i];
            if (token == "X") { if (i > 0 && !finalFrame) throw new GameException(400, "Strike is only valid as the first roll."); rolls.Add(10); continue; }
            if (token == "/") { if (i != 1 || rolls.Count == 0 || rolls[0] >= 10) throw new GameException(400, "Invalid spare."); rolls.Add(10 - rolls[0]); continue; }
            if (token.Length != 1 || token[0] is < '0' or > '9') throw new GameException(400, "Invalid roll.");
            rolls.Add(token[0] - '0');
        }
        if (rolls.Count > 1 && rolls[0] < 10 && rolls[0] + rolls[1] > 10) throw new GameException(400, "Second roll exceeds remaining pins.");
        return rolls;
    }
}
