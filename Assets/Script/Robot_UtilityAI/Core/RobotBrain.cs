using UnityEngine;
using System.Collections.Generic;

public class RobotBrain : MonoBehaviour
{
    private Robot robot;
    private List<UtilityAction> availableActions = new List<UtilityAction>();
    public UtilityAction CurrentAction { get; private set; }

    public bool isDamaged { get; set; }

    [Header("Debug Info")]
    public string currentActionName;
    public float currentActionScore;

    public void Initialize(Robot robot)
    {
        this.robot = robot;
        
        // Mencari semua komponen Aksi (beserta Scorer-nya) yang menempel di GameObject ini atau childnya
        availableActions = new List<UtilityAction>(GetComponentsInChildren<UtilityAction>());
        
        foreach (var action in availableActions)
        {
            action.Initialize(robot);
        }
    }

    public void ForceStopCurrentAction()
    {
        if (CurrentAction != null)
        {
            CurrentAction.Exit();
            CurrentAction = null;
            currentActionName = "None";
            currentActionScore = 0f;
        }
    }

    public void DecideBestAction()
    {
        UtilityAction bestAction = null;
        float highestScore = -1f;

        // Evaluasi skor semua aksi
        foreach (var action in availableActions)
        {
            float score = action.EvaluateScore();
            if (score > highestScore)
            {
                highestScore = score;
                bestAction = action;
            }
        }

        if (bestAction == null) return;

        // Jika aksi yang menang adalah aksi yang sedang berjalan, teruskan saja
        if (bestAction == CurrentAction) return;

        // Logika Interupsi (Interrupt)
        if (CurrentAction != null && !CurrentAction.IsFinished() && !CurrentAction.CanBeInterrupted())
        {
            if (highestScore < 100f)
            {
                return; // Gagal menginterupsi, lanjutkan aksi saat ini
            }
        }

        // Ganti ke aksi baru
        ChangeAction(bestAction, highestScore);
    }

    private void ChangeAction(UtilityAction newAction, float score)
    {
        if (CurrentAction != null)
        {
            CurrentAction.Exit();
        }

        CurrentAction = newAction;
        currentActionName = newAction.actionName;
        currentActionScore = score;
        
        CurrentAction.Enter();
    }

    public void UpdateBrain()
    {
        if (isDamaged) return;

        // Otak terus mengevaluasi keadaan setiap frame! Inilah inti dari Utility AI.
        DecideBestAction();
        CurrentAction?.UpdateAction();
    }

    public void FixedUpdateBrain()
    {
        if (isDamaged) return;

        CurrentAction?.FixedUpdateAction();
    }

    public void OnAnimationFinished()
    {
        if (isDamaged) return;

        CurrentAction?.OnAnimationFinished();
    }

    public float GetActionScore(string keyword)
    {
        if (availableActions == null) return 0f;
        foreach (var action in availableActions)
        {
            if (action != null && action.GetType().Name.ToLower().Contains(keyword.ToLower()))
            {
                return action.EvaluateScore();
            }
        }
        return 0f;
    }
}
