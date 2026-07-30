using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{

    [Header("General")]
    public float turnThreshold = .2f;

    [Header ("Patrol")]
    public float patrolSpeed = 3;
    public float groundCheckDistance = .7f;
    public float wallCheckDistance = .5f;
    public LayerMask groundLayer;
    public LayerMask wallLayer;


    [Header("Chase")]
    public float chaseSpeed = 5;
    public float chaseRange = 5;
    public LayerMask targetLayer;

    [Header("Melee Atk")]
    public float meleeRange = 1.2f;
    public int meleeDamage = 2;
    public float meleeCooldown = 1;

    [Header("Range Atk")]
    public float rangedRange = 5;
    public int rangeDamage = 1;
    public float rangedCooldown = 2;
    public GameObject projectilePrefab;
    public float projectileSpeed = 12;
    public float projectileLifetime = 3;
    public float rangedMoveSpeed = 2;

    [Header("Heavy Atk")]
    public float heavyRange = 6f; // Jarak jangkauan pukulan fatal
    public int heavyDamage = 5;   // Damage yang sangat besar
    public float heavyCooldown = 5f; // Jeda waktu (Cooldown) yang lama
    public float heavyDashSpeed = 25f; // Kecepatan meluncur (dash)
    public float heavyHitboxWidth = 1f; // Lebar hitbox
    public float heavyHitboxHeight = 2f; // Tinggi hitbox

    [Header("Defend")]
    public float defendCooldown = 4f;

    [Header("Damage")]
    public float knockbackDuration = .2f;
    public float knockbackForce = 30;

}
