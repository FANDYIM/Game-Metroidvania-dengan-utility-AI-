using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(Player player) : base(player) {}

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if(AttackPressed && combat.CanAttack)
            player.ChangeState(player.attackState);


        else if (JumpPressed)
        {
            player.ChangeState(player.jumpState);
        }

        else if(Mathf.Abs(MoveInput.x) <= .1f)
        {
            player.ChangeState(player.idleState);
        }
        else
        {
            animation.SetBool("isRun", !SprintPressed);
            animation.SetBool("isSprint", SprintPressed);
        }

        if (player.slidePressed && player.slideCooldownTimer <=0 )
        {
            player.ChangeState(player.slideState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        
        float speed = SprintPressed ? player.sprintSpeed : player.normalSpeed;
        float direction = Mathf.Sign(MoveInput.x);
        rb.linearVelocity = new Vector2(speed * direction, rb.linearVelocity.y);
    }


    public override void Exit()
    {
        base.Exit();
        animation.SetBool("isRun", false);
        animation.SetBool("isSprint", false);
    }
}
