using UnityEngine;

public class RobotHeavyAction : UtilityAction
{
    private bool isFinished;
    private bool isDashing;

    private void Awake()
    {
        actionName = "Heavy";
        baseScore = 1f;
    }

    public override float EvaluateScore()
    {
        // Pengecekan Cooldown 10 detik dari RobotConfig/Robot_Combat
        if (robot != null && robot.Combat != null && !robot.Combat.CanHeavyAttack())
        {
            return 0f;
        }

        return base.EvaluateScore();
    }

    public override void Enter()
    {
        base.Enter();
        isFinished = false;
        isDashing = false;

        if (robot.Combat != null)
        {
            robot.Combat.RecordHeavy();
        }

        robot.RB.linearVelocity = Vector2.zero;
        robot.Animation.SetBool("isHeavy", true);

        if (robot.CurrentTarget != null)
        {
            robot.FaceTarget(robot.CurrentTarget);
        }
    }

    // Dipanggil oleh Robot_Combat via Animation Event (TriggerHeavyDash)
    public void StartDash()
    {
        isDashing = true;
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();

        if (isDashing && robot.Config != null)
        {
            // Meluncur kencang (dash) ke arah hadap robot
            robot.RB.linearVelocity = new Vector2(robot.FacingDirection * robot.Config.heavyDashSpeed, robot.RB.linearVelocity.y);
        }
        else
        {
            robot.RB.linearVelocity = Vector2.zero;
        }
    }

    public override void Exit()
    {
        base.Exit();
        isDashing = false;
        robot.Animation.SetBool("isHeavy", false);
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();
        isFinished = true;
        isDashing = false;
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override bool IsFinished() => isFinished;
    public override bool CanBeInterrupted() => false;
}
