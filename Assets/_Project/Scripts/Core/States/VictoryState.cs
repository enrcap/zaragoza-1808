public class VictoryState : GameState
{
    public VictoryState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.Victory;
}
