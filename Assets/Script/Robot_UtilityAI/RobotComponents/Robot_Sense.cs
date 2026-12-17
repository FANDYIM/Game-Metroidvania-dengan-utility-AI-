using UnityEngine;

public class Robot_Sense : MonoBehaviour
{
    [SerializeField] private Robot robot;
    [SerializeField] private RobotConfig config;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Transform sightPoint;


    public bool IsGrounded() => Physics2D.Raycast(groundCheck.position, Vector2.down, config.groundCheckDistance, config.groundLayer);

    public bool IsAtCliff() => !IsGrounded();

    public bool IsHittingWall() => Physics2D.Raycast(wallCheck.position, Vector2.right * robot.FacingDirection, config.wallCheckDistance, config.wallLayer);

    public Transform GetChaseTarget()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);

        if(!hit)
            return null;

        Player player = hit.GetComponent<Player>();
        if (player.currentState == player.deathState)
            return null;

        return hit.transform;
    }

    public bool IsInMeleeRange(Transform target)
    {
        if(!target)
            return false;
        
        // Cek menggunakan OverlapCircle (mendeteksi keseluruhan collider/tubuh player)
        // daripada menghitung jarak ke titik Pivot (yang biasanya ada di kaki).
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.meleeRange, config.targetLayer);
        return hit != null;
    }

    public bool IsInShootingRange(Transform target)
    {
        if(!target)
            return false;
        
        // Cek menggunakan OverlapCircle (mendeteksi keseluruhan collider/tubuh player)
        // daripada menghitung jarak ke titik Pivot (yang biasanya ada di kaki).
        float distance = Vector2.Distance(target.position, attackPoint.position);
        return distance <= config.rangedRange;
    }

    public bool IsInHeavyRange(Transform target)
    {
        if (!target)
            return false;

        // Mengecek apakah pemain ada di jalur lurus depan musuh (jarak dash)
        float distance = Vector2.Distance(target.position, attackPoint.position);
        return distance <= config.heavyRange;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck == null || wallCheck == null || attackPoint == null || config == null) return;

        if (!Application.isPlaying)
            return;

        if (!DebugSettings.Instance.ShowGizmo)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * config.groundCheckDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(wallCheck.position, wallCheck.position + Vector3.right * robot.FacingDirection * config.wallCheckDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, config.chaseRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(attackPoint.position, config.meleeRange);

        Gizmos.color = Color.pink;
        Gizmos.DrawWireSphere(attackPoint.position, config.rangedRange);
    }
}
