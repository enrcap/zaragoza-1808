public class DefeatState : GameState
{
    public DefeatState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.Defeat;
}
