using UnityEngine;

public class Combat : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damage;
    public float attackRadius = .5f;
    public float attackCooldown = .5f;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public Animator HitFX;    // Efek saat mengenai musuh
    public Animator AttackFX; // Efek ayunan senjata (selalu muncul saat serang)


    public Player player;

    public bool CanAttack => Time.time >= nextAttackTime;
    public float nextAttackTime;

    public void AttackAnimationFinished()
    {
        if (player != null)
        {
            player.AttackAnimationFinished();
        }
    }

    public void Attack()
    {
        if (!CanAttack)
            return;
        
        nextAttackTime = Time.time + attackCooldown;

        Collider2D enemy = Physics2D.OverlapCircle(attackPoint.position, attackRadius, enemyLayer);

        if(enemy != null)
        {
            if (HitFX != null)
            {
                HitFX.Play("HitFX");
            }

            Health health = enemy.gameObject.GetComponent<Health>();
            if (health != null)
            {
                health.ChangeHealth(-damage, transform.position);
            }
        }
    }
}
