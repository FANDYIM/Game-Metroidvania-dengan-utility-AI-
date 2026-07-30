using UnityEngine;
using System.Collections;

public class Robot_Damage : MonoBehaviour
{
    [SerializeField] private Robot robot;
    public Health health;

    [Header("Explode FX")]
    [SerializeField] private GameObject[] explodeParts;
    [SerializeField] private Vector2 explodeSpawnOffset;
    [SerializeField] private float spawnForce = 5f;
    [SerializeField] private float torque = 5f;
    [SerializeField] private float lifetime = 2f;

    private Coroutine damageCoroutine;

    private void Awake()
    {
        if (robot == null) robot = GetComponent<Robot>();
        if (health == null) health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDamaged += HandleDamage;
            health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDamaged -= HandleDamage;
            health.OnDeath -= HandleDeath;
        }
    }

    private void HandleDamage(Vector2 sourcePosition)
    {
        if (damageCoroutine != null) StopCoroutine(damageCoroutine);
        damageCoroutine = StartCoroutine(DamageRoutine(sourcePosition));
    }

    private IEnumerator DamageRoutine(Vector2 sourcePosition)
    {
        // 1. Paksa hentikan aksi saat ini (misalnya Melee) agar exit dipanggil (isMelee = false)
        if (robot != null && robot.Brain != null)
        {
            robot.Brain.isDamaged = true;
            robot.Brain.ForceStopCurrentAction();
        }

        // 2. Hitung arah knockback
        int knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;
        float knockbackVel = knockbackDir * (robot != null && robot.Config != null ? robot.Config.knockbackForce : 5f);
        float duration = robot != null && robot.Config != null ? robot.Config.knockbackDuration : 0.2f;

        // 3. Nyalakan animasi TakeDamage
        if (robot != null && robot.Animation != null)
        {
            robot.Animation.SetBool("TakeDamage", true);
        }

        // 4. Jalankan knockback selama duration
        float timer = duration;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            if (robot != null && robot.RB != null)
            {
                robot.RB.linearVelocity = new Vector2(knockbackVel, robot.RB.linearVelocity.y);
            }
            yield return null;
        }

        // 5. Bersihkan status damage & kembalikan kontrol ke RobotBrain
        if (robot != null)
        {
            if (robot.RB != null)
                robot.RB.linearVelocity = new Vector2(0, robot.RB.linearVelocity.y);

            if (robot.Animation != null)
                robot.Animation.SetBool("TakeDamage", false);

            if (robot.Brain != null)
                robot.Brain.isDamaged = false;
        }
    }

    private void HandleDeath(Vector2 sourcePosition)
    {
        if (damageCoroutine != null) StopCoroutine(damageCoroutine);

        if (explodeParts != null && explodeParts.Length > 0)
        {
            foreach (GameObject prefab in explodeParts)
            {
                if (prefab == null) continue;

                Quaternion rotation = Quaternion.Euler(0, 0, Random.Range(0.5f, 1f)).normalized;
                Vector2 spawnPosition = (Vector2)transform.position + explodeSpawnOffset;
                GameObject part = Instantiate(prefab, spawnPosition, rotation);

                Rigidbody2D rb = part.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 randomDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(0.5f, 1f)).normalized;
                    rb.linearVelocity = randomDirection * spawnForce;
                    rb.AddTorque(Random.Range(-torque, torque), ForceMode2D.Impulse);
                }

                Destroy(part, lifetime);
            }
        }

        Destroy(gameObject);
    }
}
