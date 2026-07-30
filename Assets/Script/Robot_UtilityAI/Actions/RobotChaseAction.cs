using UnityEngine;

public class RobotChaseAction : UtilityAction
{
    private Transform target;

    private void Awake()
    {
        actionName = "Chase";
        baseScore = 1f;
    }

    public override void Enter()
    {
        base.Enter();
        robot.Animation.SetBool("isRun", true);
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();

        target = robot.Sense.GetChaseTarget();
        robot.CurrentTarget = target;

        if (target != null)
        {
            robot.FaceTarget(target);
            robot.RB.linearVelocity = new Vector2(robot.Config.chaseSpeed * robot.FacingDirection, robot.RB.linearVelocity.y);
        }
    }

    public override void Exit()
    {
        base.Exit();
        robot.Animation.SetBool("isRun", false);
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override bool CanBeInterrupted() => true;
}
