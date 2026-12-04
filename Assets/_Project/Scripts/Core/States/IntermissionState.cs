public class IntermissionState : GameState
{
    public IntermissionState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.Intermission;
}
