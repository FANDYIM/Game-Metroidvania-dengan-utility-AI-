using UnityEngine;

public class PlayerJumpState : PlayerState


{
    private const float MinJumpDuration = 0.05f;
    private const float JumpStateTimeout = 2f;
    private float jumpStartTime;

    public PlayerJumpState(Player player) : base(player) {}

    public override void Enter()
    {
        base.Enter();
        jumpStartTime = Time.time;
        animation.SetBool("isJump", true);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpForce);

        JumpPressed = false ;
        JumpReleased = false ;

    }


    public override void Update()
    {
        base.Update();

        if (CanExitJump())
            FinishJump();
        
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
        JumpPressed = false;
        JumpReleased = false;
    }

    private bool CanExitJump()
    {
        bool hasJumpedLongEnough = Time.time >= jumpStartTime + MinJumpDuration;
        bool isFallingOrLanded = rb.linearVelocity.y <= 0;
        bool reachedTimeout = Time.time >= jumpStartTime + JumpStateTimeout;

        return hasJumpedLongEnough && ((player.isGrounded && isFallingOrLanded) || reachedTimeout);
    }

    private void FinishJump()
    {
        if (Mathf.Abs(MoveInput.x) > .1f)
            player.ChangeState(player.moveState);
        else
            player.ChangeState(player.idleState);
    }

}
