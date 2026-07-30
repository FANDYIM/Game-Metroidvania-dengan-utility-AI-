using UnityEngine;

public class RobotDodgeAction : UtilityAction
{
    private bool isFinished;
    private float dodgeStartTime;
    public float dodgeDuration = 0.5f;

    private void Awake()
    {
        actionName = "Dodge";
        baseScore = 100f; // Skor tinggi agar menginterupsi saat dipicu oleh ancaman/HP
    }

    public override float EvaluateScore()
    {
        // Pengecekan Cooldown 10 detik dari RobotConfig/Robot_Combat
        if (robot != null && robot.Combat != null && !robot.Combat.CanDodge())
        {
            return 0f;
        }

        return base.EvaluateScore();
    }

    public override void Enter()
    {
        base.Enter();
        isFinished = false;
        dodgeStartTime = Time.time;

        if (robot.Combat != null)
        {
            robot.Combat.RecordDodge();
        }

        robot.Animation.SetBool("isDodge", true);

        if (robot.CurrentTarget != null)
        {
            robot.FaceTarget(robot.CurrentTarget);
        }
    }

    public override void UpdateAction()
    {
        base.UpdateAction();
        if (Time.time >= dodgeStartTime + dodgeDuration)
        {
            isFinished = true;
        }
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();
        // Meluncur menghindar mundur (berlawanan dengan arah hadap)
        float dodgeSpeed = robot.Config != null ? robot.Config.chaseSpeed * 1.5f : 7.5f;
        robot.RB.linearVelocity = new Vector2(-robot.FacingDirection * dodgeSpeed, robot.RB.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        robot.Animation.SetBool("isDodge", false);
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
