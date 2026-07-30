using UnityEngine;

public class RangedAttackState : State
{

    protected override string AnimBoolName => "isShooting";
    private bool attackFinished;
    private Transform target;

    public RangedAttackState(Enemy enemy) : base (enemy){}


    public override void Enter()
    {
        base.Enter();
    }

    public override void FixedUpdate()
    {
        //1. Memeriksa target/player
        target = sense.GetChaseTarget();
        enemy.CurrentTarget = target;
        
        rb.linearVelocity = new Vector2(config.rangedMoveSpeed * enemy.FacingDirection, rb.linearVelocity.y);

        if(!target)
        {
            stateMachine.ChangeState(new PatrolState(enemy));
            return;
        }

        enemy.FaceTarget(target);
        //2. apakah bisa menjalankan melee attack
        if (sense.IsInMeleeRange(target) && combat.CanMeleeAttack())
        {
            stateMachine.ChangeState(new MeleeAttackState(enemy));
            return;
        }

        //3. apakah bisa menjalankan range attack
        if (!sense.IsInShootingRange(target))
        {
            stateMachine.ChangeState(new ChaseState(enemy));
            return;
        }

        //5. Memeriksa rintangan (jurang/tembok) untuk mencapai ke target
        if(sense.IsHittingWall() || sense.IsAtCliff())
        {
            stateMachine.ChangeState(new IdleState(enemy));
            return;
        }

        //6. Bergerak menuju target
        rb.linearVelocity = new Vector2(config.rangedMoveSpeed * enemy.FacingDirection , rb.linearVelocity.y);
    }

    public override void OnAnimationFinished()
    {
        stateMachine.ChangeState(new IdleState(enemy));
    }

}
