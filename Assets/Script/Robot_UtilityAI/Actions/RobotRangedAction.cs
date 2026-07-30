using UnityEngine;

public class RobotRangedAction : UtilityAction
{
    private Transform target;

    private void Awake()
    {
        actionName = "Ranged";
        baseScore = 1f;
    }

    public override void Enter()
    {
        base.Enter();
        robot.Animation.SetBool("isShooting", true);

        target = robot.Sense.GetChaseTarget();
        robot.CurrentTarget = target;

        if (target != null)
        {
            robot.FaceTarget(target);
        }
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();

        target = robot.Sense.GetChaseTarget();
        robot.CurrentTarget = target;

        if (target != null)
        {
            robot.FaceTarget(target);

            if (robot.Sense.IsHittingWall() || robot.Sense.IsAtCliff())
            {
                robot.RB.linearVelocity = new Vector2(0, robot.RB.linearVelocity.y);
            }
            else
            {
                float moveSpeed = robot.Config.patrolSpeed * 0.5f;
                robot.RB.linearVelocity = new Vector2(moveSpeed * robot.FacingDirection, robot.RB.linearVelocity.y);
            }
        }
        else
        {
            robot.RB.linearVelocity = new Vector2(0, robot.RB.linearVelocity.y);
        }
    }

    public override void Exit()
    {
        base.Exit();
        robot.Animation.SetBool("isShooting", false);
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override bool CanBeInterrupted() => true;
}
