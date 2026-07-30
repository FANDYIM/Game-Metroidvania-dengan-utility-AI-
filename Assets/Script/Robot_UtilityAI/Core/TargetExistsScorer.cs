using UnityEngine;

// Scorer ini mengecek apakah musuh melihat pemain atau tidak.
// Output mentah: 1 jika melihat, 0 jika tidak melihat.
public class TargetExistsScorer : UtilityScorer
{
    protected override float GetRawInput(Robot robot)
    {
        return robot.Sense.GetChaseTarget() != null ? 1f : 0f;
    }
}
