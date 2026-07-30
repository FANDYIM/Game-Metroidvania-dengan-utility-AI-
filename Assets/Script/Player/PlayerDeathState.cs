using UnityEngine;

public class PlayerDeathState : PlayerState
{
    public float knockbackVelocity;
    public float knockbackDuration;
    private bool isTimeSlow;



    public PlayerDeathState(Player player) : base (player){}

    public void SetParameters(int knockbackDirection)
    {
        knockbackVelocity = knockbackDirection * knockbackDirection * damage.knockbackForce;
    }

    public override void Enter()
    {
        base.Enter();
        Time.timeScale = .3f;
        isTimeSlow = true;
        animation.SetBool("isDead", true);

        knockbackDuration = damage.knockbackDuration;
        player.rb.linearVelocity = new Vector2(knockbackVelocity, player.rb.linearVelocity.y);
    }

    public override void FixedUpdate()
    {
        knockbackDuration -= Time.fixedDeltaTime;

        if(knockbackDuration <= 0)
        {
            if(isTimeSlow)
            {
                Time.timeScale = 1f;
                isTimeSlow = false;
            }
            if(player.isGrounded)
                player.rb.linearVelocity = Vector2.zero;
        }
    }

    public override void Exit()
    {
        base.Exit();
        animation.SetBool("isDead", false);
    }
}
