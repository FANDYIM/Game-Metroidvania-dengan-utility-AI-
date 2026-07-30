using UnityEngine;

public class ChaseState : State
{
    private Transform target;
    protected override string AnimBoolName => "isRun";

    public ChaseState(Enemy enemy) : base (enemy){}

    public override void FixedUpdate()
    {
        // 1. Dapatkan target terlebih dahulu
        target = sense.GetChaseTarget();
        enemy.CurrentTarget = target;

        // ==========================================
        // 0. CEK KONDISI PRIORITAS STAGE 2 (HP <= 20%)
        // ==========================================
        Health enemyHealth = enemy.GetComponent<Health>();
        if (enemyHealth != null)
        {
            float healthPercentage = (float)enemyHealth.health / enemyHealth.maxHealth;
            if (healthPercentage <= 0.2f)
            {
                // Prioritas 1: Bertahan jika sedang tidak cooldown
                if (combat.CanDefend())
                {
                    stateMachine.ChangeState(new DefendState(enemy));
                    return;
                }
                
                // Prioritas 2: Mengamuk (Heavy Attack) jika target dalam jarak lurus dan tidak cooldown
                if (target != null && combat.CanHeavyAttack() && sense.IsInHeavyRange(target))
                {
                    stateMachine.ChangeState(new HeavyAttackState(enemy));
                    return;
                }
            }
        }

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
        if (sense.IsInShootingRange(target) && combat.CanRangedAttack())
        {
            stateMachine.ChangeState(new RangedAttackState(enemy));
            return;
        }

        //4. jika sudah dekat dengan target maka hentikan ChaseState
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if(distance <= config.turnThreshold)
        {
            stateMachine.ChangeState(new IdleState(enemy));
            return;
        }

        //5. Memeriksa rintangan (jurang/tembok) untuk mencapai ke target
        if(sense.IsHittingWall() || sense.IsAtCliff())
        {
            stateMachine.ChangeState(new IdleState(enemy));
            return;
        }

        //6. Bergerak menuju target
        rb.linearVelocity = new Vector2(config.chaseSpeed * enemy.FacingDirection , rb.linearVelocity.y);
    }
    
    public override void Exit()
    {
        base.Exit();
        rb.linearVelocity = Vector2.zero;
    }
    
}
