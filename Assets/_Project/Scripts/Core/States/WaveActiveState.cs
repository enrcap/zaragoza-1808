public class WaveActiveState : GameState
{
    public WaveActiveState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.WaveActive;
}
