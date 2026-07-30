using UnityEngine;

public class DodgeState : State
{
    // Pastikan nama parameter di Animator sesuai, misal "isDodge"
    protected override string AnimBoolName => "isDodge"; 

    private float dodgeTimer;
    private float dodgeDuration = 0.5f; // Berapa lama menghindar
    private float dodgeSpeed = 15f; // Kecepatan mundur

    public DodgeState(Enemy enemy) : base(enemy)
    {
    }

    public override void Enter()
    {
        base.Enter();
        dodgeTimer = dodgeDuration;

        // Dorong musuh ke arah belakang (berlawanan dengan arah menghadap)
        rb.linearVelocity = new Vector2(-enemy.FacingDirection * dodgeSpeed, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        
        dodgeTimer -= Time.deltaTime;
        if (dodgeTimer <= 0)
        {
            // Kembali ke Idle setelah durasi dodge habis
            stateMachine.ChangeState(new IdleState(enemy));
        }
    }

    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();
        // Panggil ini dari Animation Event di akhir animasi Dodge
        // stateMachine.ChangeState(enemy.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        // Bersihkan variabel atau kembalikan kecepatan ke normal
    }
}