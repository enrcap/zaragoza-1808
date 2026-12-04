public class MainMenuState : GameState
{
    public MainMenuState(GameManager manager) : base(manager)
    {
    }

    public override GamePhase Phase => GamePhase.MainMenu;
}
