using UnityEngine;

// Menghasilkan 1 jika pemain berada di dalam jarak serangan (sesuai config), 0 jika di luar jarak.
public class InRangeScorer : UtilityScorer
{
    public AttackType attackType;

    protected override float GetRawInput(Robot robot)
    {
        Transform target = robot.Sense.GetChaseTarget();
        if (target == null) return 0f;

        bool inRange = false;
        switch (attackType)
        {
            case AttackType.Melee: 
                inRange = robot.Sense.IsInMeleeRange(target); 
                break;
            case AttackType.Ranged: 
                inRange = robot.Sense.IsInShootingRange(target); 
                break;
            case AttackType.Heavy: 
                inRange = robot.Sense.IsInHeavyRange(target); 
                break;
            case AttackType.Defend:
                inRange = true; // Defend tidak butuh jarak tertentu
                break;
        }

        return inRange ? 1f : 0f;
    }
}
