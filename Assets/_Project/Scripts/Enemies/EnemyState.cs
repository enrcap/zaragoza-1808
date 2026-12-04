public abstract class EnemyState
{
    protected FsmBrain brain;
    protected Enemy enemy;

    protected EnemyState(FsmBrain brain, Enemy enemy)
    {
        this.brain = brain;
        this.enemy = enemy;
    }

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
