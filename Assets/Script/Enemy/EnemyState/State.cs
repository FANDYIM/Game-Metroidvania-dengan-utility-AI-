using UnityEngine;

public abstract class State 
{
    protected Rigidbody2D rb;
    protected Animator animation;
    protected virtual string AnimBoolName => null;
    protected EnemyConfig config;
    protected Enemy_Sense sense;
    protected Enemy_Combat combat;
    protected StateMachine stateMachine;
    protected Enemy enemy;

    protected State(Enemy enemy)
    {
        rb = enemy.RB;
        animation = enemy.Animation;
        config = enemy.Config;
        sense = enemy.Sense;
        combat = enemy.Combat;
        stateMachine = enemy.StateMachine;
        this.enemy = enemy;
    }

    public virtual void Enter()
    {
        if(!string.IsNullOrEmpty(AnimBoolName))
            animation.SetBool(AnimBoolName, true);
    }
    public virtual void Update(){}
    public virtual void FixedUpdate(){}

    public virtual void OnAnimationFinished(){}
    public virtual void Exit()
    {
        if(!string.IsNullOrEmpty(AnimBoolName))
            animation.SetBool(AnimBoolName, false);
    }
}
