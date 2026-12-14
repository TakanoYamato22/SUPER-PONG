public enum MatchOutcome
{
    Victory,
    Defeat
}

public enum MatchParticipant
{
    None,
    Player1,
    Player2,
    Cpu,
    Boss,
    PlayerTeam
}

public enum MatchEndReason
{
    PlayerHpDepleted,
    BossHpDepleted,
    SpecialDefeat
}

public sealed class MatchResult
{
    public GameMode Mode { get; }
    public StageData Stage { get; }
    public MatchOutcome Outcome { get; }
    public MatchParticipant Winner { get; }
    public MatchParticipant Loser { get; }
    public MatchEndReason Reason { get; }

    public MatchResult(GameMode mode, StageData stage, MatchOutcome outcome,
        MatchParticipant winner, MatchParticipant loser, MatchEndReason reason)
    {
        Mode = mode;
        Stage = stage;
        Outcome = outcome;
        Winner = winner;
        Loser = loser;
        Reason = reason;
    }

    public string GetDisplayText()
    {
        if (Mode == GameMode.BOSS)
            return Outcome == MatchOutcome.Victory ? "GAME CLEAR" : "GAME OVER";

        return Winner switch
        {
            MatchParticipant.Player1 => "PLAYER 1 WIN",
            MatchParticipant.Player2 => "PLAYER 2 WIN",
            MatchParticipant.Cpu => "CPU WIN",
            _ => "MATCH ENDED"
        };
    }
}
