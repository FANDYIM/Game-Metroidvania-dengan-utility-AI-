using UnityEngine;

public class PlayerAttackState : PlayerState
{
    private const float AttackStateTimeout = 0.35f;
    private float attackStartTime;

    public PlayerAttackState(Player player) : base(player) { }


    public override void Enter()
    {
        base.Enter();

        AttackPressed = false; // Mengonsumsi input sekali agar ketika ditekan tidak auto input
        attackStartTime = Time.time;
        animation.SetBool("isAttack", true);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        player.isAttacking = true; // Penanda untuk Utility AI Enemy

        // --- Efek Serangan dipindahkan ke sini ---
        if (player.combat.AttackFX != null)
        {
            SpriteRenderer attackSprite = player.combat.AttackFX.GetComponent<SpriteRenderer>();
            /*if (attackSprite != null)
            {
                switch (player.activeElementID)
                {
                    case 1: attackSprite.color = player.normalColor; break;
                    case 2: attackSprite.color = player.fireColor; break;
                    case 3: attackSprite.color = player.waterColor; break;
                    default: attackSprite.color = player.normalColor; break;
                }
            }*/
            player.combat.AttackFX.Play("AttackFX", -1, 0f); 
        }
    }

    public override void Update()
    {
        base.Update();

        if (Time.time >= attackStartTime + AttackStateTimeout)
            FinishAttack();
    }

    public override void AttackAnimationFinished()
    {
        FinishAttack();
    }

    private void FinishAttack()
    {
        if (Mathf.Abs(MoveInput.x) > .1f)
            player.ChangeState(player.moveState);
        else
            player.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();

        animation.SetBool("isAttack", false);
        AttackPressed = false; // Mencegah spam input
        
        player.isAttacking = false; // Reset penanda
    }

}
