using UnityEngine;

public class RobotPatrolAction : UtilityAction
{
    private void Awake()
    {
        actionName = "Patrol";
        baseScore = 0.5f;
    }

    public override void Enter()
    {
        base.Enter();
        robot.Animation.SetBool("isWalk", true);
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();

        if (robot.Sense.IsHittingWall() || robot.Sense.IsAtCliff())
        {
            robot.Flip();
            return;
        }

        robot.RB.linearVelocity = new Vector2(robot.Config.patrolSpeed * robot.FacingDirection, robot.RB.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        robot.Animation.SetBool("isWalk", false);
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override bool CanBeInterrupted() => true;
}
