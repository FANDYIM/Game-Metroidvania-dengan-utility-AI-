using UnityEngine;

public class RobotMeleeAction : UtilityAction
{
    private bool isFinished;

    private void Awake()
    {
        actionName = "Melee";
        baseScore = 1f;
    }

    public override void Enter()
    {
        base.Enter();
        isFinished = false;

        robot.RB.linearVelocity = Vector2.zero;
        robot.Animation.SetBool("isMelee", true);

        if (robot.CurrentTarget != null)
        {
            robot.FaceTarget(robot.CurrentTarget);
        }
    }

    public override void Exit()
    {
        base.Exit();
        robot.Animation.SetBool("isMelee", false);
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();
        isFinished = true;
    }

    public override bool IsFinished() => isFinished;

    public override bool CanBeInterrupted() => false;
}
