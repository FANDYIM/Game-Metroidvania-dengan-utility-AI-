using UnityEngine;

public enum AttackType
{
    Melee,
    Ranged,
    Stomp,
    Heavy,
    Defend,
    Dodge
}

// Menghasilkan 1 jika aksi sudah siap (selesai cooldown), 0 jika masih cooldown.
// Jika kurva yang digunakan adalah linear, scorer ini akan otomatis membatalkan aksi jika sedang cooldown.
public class CooldownScorer : UtilityScorer
{
    public AttackType attackType;

    protected override float GetRawInput(Robot robot)
    {
        bool isReady = false;
        switch (attackType)
        {
            case AttackType.Melee: isReady = robot.Combat.CanMeleeAttack(); break;
            case AttackType.Ranged: isReady = robot.Combat.CanRangedAttack(); break;
            case AttackType.Heavy: isReady = robot.Combat.CanHeavyAttack(); break;
            case AttackType.Defend: isReady = robot.Combat.CanDefend(); break;
            case AttackType.Dodge: isReady = robot.Combat.CanDodge(); break;
        }

        return isReady ? 1f : 0f;
    }
}
