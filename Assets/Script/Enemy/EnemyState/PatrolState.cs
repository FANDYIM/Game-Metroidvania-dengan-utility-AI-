using UnityEngine;

public class PatrolState : State
{
    protected override string AnimBoolName => "isWalk";
    public PatrolState(Enemy enemy) : base(enemy) {}

    public override void FixedUpdate()
    {
        if(sense.GetChaseTarget())
        {
            stateMachine.ChangeState(new ChaseState(enemy));
            return;
        }
        
        if(sense.IsHittingWall() || sense.IsAtCliff())
        {
            enemy.Flip();
            return;
        }
        rb.linearVelocity = new Vector2(config.patrolSpeed * enemy.FacingDirection, rb.linearVelocity.y);
    }
}
