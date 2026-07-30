using UnityEngine;

// Menghasilkan nilai 1 jika pemain sedang mengayunkan serangan (isAttacking = true).
public class IsAttackedScorer : UtilityScorer
{
    protected override float GetRawInput(Robot robot)
    {
        Transform target = robot.Sense.GetChaseTarget();
        if (target != null)
        {
            Player playerScript = target.GetComponent<Player>();
            if (playerScript != null && playerScript.isAttacking)
            {
                return 1f; // Pemain sedang menyerang!
            }
        }
        return 0f;
    }
}
