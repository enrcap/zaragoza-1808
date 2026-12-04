public abstract class GameState
{
    protected GameManager manager;

    protected GameState(GameManager manager)
    {
        this.manager = manager;
    }

    public abstract GamePhase Phase { get; }

    public virtual void Enter()
    {
    }

    public virtual void Tick()
    {
    }

    public virtual void Exit()
    {
    }
}
