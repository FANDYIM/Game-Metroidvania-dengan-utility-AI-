using System;
using UnityEngine;

public class PlayerCrouchState : PlayerState
{
    public PlayerCrouchState(Player player) : base(player) {}

    public override void Enter()
    {
        base.Enter();

        animation.SetBool("isCrouch", true);
        player.SetColliderSlide();
    }


    public override void Update()
    {
        base.Update();

        if(JumpPressed)
        {
            player.ChangeState(player.jumpState);
        }
        else if(MoveInput.y > - 1f && !player.CheckForCeiling())
        {
            player.ChangeState(player.idleState);
        }
    }


    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if(Mathf.Abs(MoveInput.x) > .1f)
        {
            float direction = Mathf.Sign(MoveInput.x);
            rb.linearVelocity = new Vector2(player.normalSpeed * direction, rb.linearVelocityY);
        }
        else 
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    public override void Exit()
    {
        base.Exit();
        animation.SetBool("isCrouch", false);
        player.SetColliderNormal();
    }
}
