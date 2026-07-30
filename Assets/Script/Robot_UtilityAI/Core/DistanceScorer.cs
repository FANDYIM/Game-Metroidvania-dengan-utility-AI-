using UnityEngine;

// Scorer ini mengukur jarak antara Robot dan Pemain.
// Input dinormalisasi menggunakan maxDistance (1 = sejauh maxDistance, 0 = bersentuhan).
public class DistanceScorer : UtilityScorer
{
    [Tooltip("Jarak maksimal untuk diukur (jika lebih jauh dari ini, nilainya tetap dianggap 1)")]
    public float maxDistance = 10f;

    protected override float GetRawInput(Robot robot)
    {
        Transform target = robot.Sense.GetChaseTarget();
        // Jika tidak ada target, asumsikan target berada di jarak maksimal
        if (target == null) return maxDistance; 

        return Vector2.Distance(robot.transform.position, target.position);
    }

    protected override float NormalizeInput(float rawInput)
    {
        return Mathf.Clamp01(rawInput / maxDistance);
    }
}
