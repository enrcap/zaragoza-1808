public class EscapeState : GameState
{
    public EscapeState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.Escape;
}
