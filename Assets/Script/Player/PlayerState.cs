using UnityEngine;

public abstract class PlayerState
{
    protected Player player;
    protected Animator animation;
    protected Rigidbody2D rb;
    
    protected Combat combat;
    protected Damage damage;


    protected bool JumpPressed { get => player.jumpPressed; set => player.jumpPressed = value; }
    protected bool JumpReleased { get => player.jumpReleased; set => player.jumpReleased = value; }
    protected bool SprintPressed => player.sprintPressed;
    protected bool AttackPressed { get => player.attackPressed; set => player.attackPressed = value; }
    protected Vector2 MoveInput => player.moveInput;


    public PlayerState (Player player)
    {
        this.player = player;
        this.animation = player.animation;
        this.rb = player.rb;
        combat = player.combat;
        damage = player.damage;
    }


    public virtual void Enter() {}
    public virtual void Exit() {}


    public virtual void Update() {}
    public virtual void FixedUpdate() {}
    public virtual void AttackAnimationFinished() {}
}
