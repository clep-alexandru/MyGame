namespace TheAdventure;

public sealed record WordleStats
{
    public int Wins { get; init; }

    public int Losses { get; init; }

    public int BestStreak { get; init; }

    public int CurrentStreak { get; init; }

    public WordleStats WithWin()
    {
        var newStreak = CurrentStreak + 1;
        return this with
        {
            Wins = Wins + 1,
            CurrentStreak = newStreak,
            BestStreak = Math.Max(BestStreak, newStreak)
        };
    }

    public WordleStats WithLoss()
    {
        return this with
        {
            Losses = Losses + 1,
            CurrentStreak = 0
        };
    }
}
