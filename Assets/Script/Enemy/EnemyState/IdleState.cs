using UnityEngine;

public class IdleState : State
{
    private Transform target;
    protected override string AnimBoolName => "isIdle";

    public IdleState(Enemy enemy) : base (enemy){}

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = Vector2.zero;
    }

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

        //2. memeriksa seberapa dekat dengan target
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if(distance <= config.turnThreshold)
        {   
            // jika sudah cukup dekat, berhenti mengubah Vector
            rb.linearVelocity = Vector2.zero;
            return;
        }

        //3. memeriksa apakah ada rintangan
        if(sense.IsHittingWall() || sense.IsAtCliff())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        //4. jika ada target, tidak ada rintangan, namun belum dekat dengan target
        stateMachine.ChangeState(new ChaseState(enemy));
    }
    
}
