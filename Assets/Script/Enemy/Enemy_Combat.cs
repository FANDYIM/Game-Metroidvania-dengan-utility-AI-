using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [Header("Defense Settings")]
    public Animator shieldFX; // Efek energi pelindung saat bertahan

    private EnemyConfig config;
    private Enemy enemy;

    private float lastMeleeTime;
    private float lastRangedTime;
    private float lastHeavyTime;
    private float lastDefendTime;

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        config = enemy.Config;
    }

    public bool CanMeleeAttack() => config != null && Time.time >= lastMeleeTime + config.meleeCooldown;
    public bool CanRangedAttack() => config != null && Time.time >= lastRangedTime + config.rangedCooldown;
    public bool CanHeavyAttack() => config != null && Time.time >= lastHeavyTime + config.heavyCooldown;
    public bool CanDefend() => config != null && Time.time >= lastDefendTime + config.defendCooldown;

    public void RecordDefend()
    {
        lastDefendTime = Time.time;
    }

    public void PeformMeleeAttack()
    {
        lastMeleeTime = Time.time;
        if (attackPoint == null || config == null) return;

        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.meleeRange, config.targetLayer);
        if(!hit)
            return;

        Health health = hit.GetComponentInChildren<Health>();

        if(health != null)
            health.ChangeHealth(-config.meleeDamage, transform.position);
    }

    public void PeformRangedAttack()
    {
        if (!CanRangedAttack()) return;

        lastRangedTime = Time.time;
        if (attackPoint == null || config == null) return;

        // Arah tembakan lurus mendatar (horizontal)
        Vector2 fireDirection = new Vector2(enemy != null ? enemy.FacingDirection : 1f, 0f);

        // Spawn peluru 100% presisi di titik tengah attackPoint.position
        GameObject newProjectile = Instantiate(config.projectilePrefab, attackPoint.position, Quaternion.identity);

        if (enemy != null && enemy.FacingDirection < 0)
        {
            Vector3 scale = newProjectile.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            newProjectile.transform.localScale = scale;
        }

        Projectile projectile = newProjectile.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Damage = config.rangeDamage;
            projectile.Lifetime = config.projectileLifetime;
        }

        Rigidbody2D rb = newProjectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = fireDirection * config.projectileSpeed;
        }
    }

    public void PerformHeavyAttack()
    {
        lastHeavyTime = Time.time;
        if (attackPoint == null || config == null) return;

        // Membuat hitbox berbentuk balok di depan musuh (untuk dash attack)
        Vector2 boxSize = new Vector2(config.heavyRange, config.heavyHitboxHeight);
        Vector2 boxCenter = (Vector2)attackPoint.position + new Vector2(enemy.FacingDirection * (config.heavyRange / 2), 0);

        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f, config.targetLayer);

        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponentInChildren<Health>();
            if (health != null)
            {
                health.ChangeHealth(-config.heavyDamage, transform.position);
            }
        }
    }

    // Dipanggil dari Animation Event untuk memulai efek meluncur
    public void TriggerHeavyDash()
    {
        if (enemy != null && config != null)
        {
            enemy.RB.linearVelocity = new Vector2(enemy.FacingDirection * config.heavyDashSpeed, enemy.RB.linearVelocity.y);
        }
    }
}
