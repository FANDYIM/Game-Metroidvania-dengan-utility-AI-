using UnityEngine;

public class PlayerSlideState : PlayerState

{
    private float slideTimer;

    public PlayerSlideState(Player player) : base(player) {}


    public override void Enter()
    {
        base.Enter();
        animation.SetBool("isSlide", true);
        player.SetColliderSlide();
        slideTimer = player.slideDuration;
        
        player.slidePressed = false;
    }

    

    public override void Update()
    {
        base.Update();
        slideTimer -= Time.deltaTime;

        player.rb.linearVelocity = new Vector2(player.slideSpeed * player.facingDirection, player.rb.linearVelocity.y);

        if(slideTimer <= 0)
        {
            if(player.moveInput.x !=0)
                player.ChangeState(player.moveState);
            else
                player.ChangeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.SetColliderNormal();
        animation.SetBool("isSlide", false);

        player.slideCooldownTimer = player.slideCooldown;
        player.rb.linearVelocity = new Vector2(0, player.rb.linearVelocity.y);
    }

}

    
