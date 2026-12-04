public class IntroState : GameState
{
    public IntroState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.Intro;
}
