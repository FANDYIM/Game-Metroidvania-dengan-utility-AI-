using UnityEngine;

public class RobotIdleAction : UtilityAction
{
    private void Awake()
    {
        actionName = "Idle";
        baseScore = 0.1f;
    }

    public override void Enter()
    {
        base.Enter();
        if (robot.Animation != null)
        {
            robot.Animation.SetBool("isIdle", true);
        }
        if (robot.RB != null)
        {
            robot.RB.linearVelocity = Vector2.zero;
        }
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();
        if (robot.RB != null)
        {
            robot.RB.linearVelocity = Vector2.zero;
        }
    }

    public override void Exit()
    {
        base.Exit();
        if (robot.Animation != null)
        {
            robot.Animation.SetBool("isIdle", false);
        }
    }

    public override bool CanBeInterrupted() => true;
}
