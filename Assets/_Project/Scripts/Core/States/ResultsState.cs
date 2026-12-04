public class ResultsState : GameState
{
    public ResultsState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.Results;
}
