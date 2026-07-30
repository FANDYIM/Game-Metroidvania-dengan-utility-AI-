using UnityEngine;

public class Enemy_Damage : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    public Health health;

    [Header("Explode FX")]
    [SerializeField] private GameObject[] explodeParts;
    [SerializeField] private Vector2 explodeSpawnOffset;
    [SerializeField] private float spawnForce = 5;
    [SerializeField] private float torque = 5;
    [SerializeField] private float lifetime = 2;

    private void OnEnable()
    {
        health.OnDamaged += HandleDamage; 
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage; 
        health.OnDeath -= HandleDeath;
    }

    void HandleDamage(Vector2 sourcePosition)
    {
        int knockbackDir = 0;
        knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;
        enemy.StateMachine.ChangeState(new DamagedState(enemy, knockbackDir));
    }

    void HandleDeath(Vector2 sourcePosition)
    {
        foreach (GameObject prefab in explodeParts)
        {
            Quaternion rotation = Quaternion.Euler(0,0, Random.Range(0.5f, 1)).normalized;
            Vector2 spawnPosition = (Vector2)transform.position + explodeSpawnOffset;
            GameObject part = Instantiate(prefab, spawnPosition, rotation);

            Rigidbody2D rb = part.GetComponent<Rigidbody2D>();

            Vector2 randomDirection = new Vector2(Random.Range(-1,1) , Random.Range(.5f,1)).normalized;
            rb.linearVelocity = randomDirection * spawnForce;
            rb.AddTorque(Random.Range(-torque, torque), ForceMode2D.Impulse);

            Destroy(part, lifetime);
        }

        Destroy(gameObject);
    }
}
