using UnityEngine;

// Mengevaluasi persentase HP (0 sampai 1).
// Berguna untuk mengaktifkan Stage 2 (Stomp, Heavy, Defend) saat HP menipis.
public class HealthScorer : UtilityScorer
{
    private Health robotHealth;

    protected override float GetRawInput(Robot robot)
    {
        if (robotHealth == null)
            robotHealth = robot.GetComponent<Health>();
            
        if (robotHealth == null || robotHealth.maxHealth == 0) return 1f;

        return (float)robotHealth.health / robotHealth.maxHealth;
    }
}
