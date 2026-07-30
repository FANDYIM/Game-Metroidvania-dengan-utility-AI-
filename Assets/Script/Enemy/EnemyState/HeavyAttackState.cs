using UnityEngine;

public class HeavyAttackState : State
{
    protected override string AnimBoolName => "isHeavy";

    public HeavyAttackState(Enemy enemy) : base(enemy) {}

    public override void Enter()
    {
        base.Enter();
        
        // Hentikan laju awal musuh
        rb.linearVelocity = Vector2.zero;

        // Hadap ke player bersiap-siap
        Transform target = sense.GetChaseTarget();
        if (target != null)
        {
            enemy.FaceTarget(target);
        }
    }

    public override void Update()
    {
        base.Update();
        // Logika Update kosong karena semuanya (Dash & Damage) akan dikendalikan 
        // melalui Animation Event di Unity.
    }

    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();
        
        // Dipanggil dari Animation Event di akhir animasi
        stateMachine.ChangeState(new IdleState(enemy));
    }

    public override void Exit()
    {
        base.Exit();
        rb.linearVelocity = Vector2.zero; // Memastikan musuh berhenti meluncur saat keluar state
    }
}
