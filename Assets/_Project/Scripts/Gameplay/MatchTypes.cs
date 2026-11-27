namespace Lukamari.Gameplay
{
    public enum MatchPhase : byte
    {
        WaitingToStart = 0,
        Countdown = 1,
        HuntAndSneak = 2,
        Ended = 3
    }

    public enum MatchWinReason : byte
    {
        None = 0,
        HidersSurvivedTimer = 1,
        HiderDhapInstantWin = 2,
        SeekerCapturedAll = 3
    }

    public enum HiderMatchState : byte
    {
        Active = 0,
        Captured = 1
    }
}
