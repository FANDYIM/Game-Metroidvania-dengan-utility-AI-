using UnityEngine;

public class DefendState : State
{
    // Pastikan nama parameter di Animator sesuai, misal "isDefend"
    protected override string AnimBoolName => "isDefend"; 

    private float defendTimer;
    private float defendDuration = 2f; // Lama bertahan (2 detik)

    public DefendState(Enemy enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        // Rekam waktu defend untuk keperluan cooldown
        combat.RecordDefend();
        
        // 1. Hentikan pergerakan musuh
        rb.linearVelocity = Vector2.zero;
        
        // 2. Mulai timer
        defendTimer = defendDuration;

        // 3. Nyalakan efek Shield Energy
        if (combat.shieldFX != null)
        {
            combat.shieldFX.gameObject.SetActive(true);
            combat.shieldFX.Play("ShieldFX");
        }
    }

    public override void Update()
    {
        base.Update();
        
        // Hitung mundur waktu bertahan
        defendTimer -= Time.deltaTime;
        
        if (defendTimer <= 0)
        {
            stateMachine.ChangeState(new IdleState(enemy));
        }
    }

    public override void Exit()
    {
        base.Exit();
        // Matikan efek shield
        if (combat.shieldFX != null)
        {
            combat.shieldFX.gameObject.SetActive(false);
        }
    }
}
