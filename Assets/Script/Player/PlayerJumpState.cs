using UnityEngine;

public class PlayerJumpState : PlayerState


{

    public PlayerJumpState(Player player) : base(player) {}

    public override void Enter()
    {
        base.Enter();
        animation.SetBool("isJump", true);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpForce);

        JumpPressed = false ;
        JumpReleased = false ;

    }


    public override void Update()
    {
        base.Update();

        if (player.isGrounded && rb.linearVelocity.y <= 0)
            player.ChangeState(player.idleState);
        
    }


    public override void FixedUpdate()
    {
        base.FixedUpdate();
        player.ApplyVariableGravity();

        if(JumpReleased && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity= new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * player.jumpCutMultiplier);
            JumpReleased = false;
        }
        
        float speed = SprintPressed ? player.sprintSpeed : player.normalSpeed;
        float targetSpeed = speed * MoveInput.x;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);

    }

    public override void Exit()
    {
        base.Exit();
        animation.SetBool("isJump", false);
    }

}
