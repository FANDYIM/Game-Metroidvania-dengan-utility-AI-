using UnityEngine;

public class RobotDefendAction : UtilityAction
{
    private bool isFinished;
    private float defendStartTime;
    public float defendDuration = 2f; // Durasi shield 2 detik

    private void Awake()
    {
        actionName = "Defend";
        baseScore = 1f;
    }

    public override void Enter()
    {
        base.Enter();
        isFinished = false;
        defendStartTime = Time.time;

        robot.RB.linearVelocity = Vector2.zero;
        robot.Animation.SetBool("isDefend", true);

        if (robot.Combat != null)
        {
            robot.Combat.RecordDefend();
            robot.Combat.PlayShieldFX();
        }
    }

    public override void UpdateAction()
    {
        base.UpdateAction();
        if (Time.time >= defendStartTime + defendDuration)
        {
            isFinished = true;
        }
    }

    public override void FixedUpdateAction()
    {
        base.FixedUpdateAction();
        robot.RB.linearVelocity = Vector2.zero;
    }

    public override void Exit()
    {
        base.Exit();
        robot.Animation.SetBool("isDefend", false);
        robot.RB.linearVelocity = Vector2.zero;
        robot.Combat.StopShieldFX();
    }

    public override void OnAnimationFinished()
    {
        base.OnAnimationFinished();
        isFinished = true;
    }

    public override bool IsFinished() => isFinished;
    public override bool CanBeInterrupted() => false;
}
