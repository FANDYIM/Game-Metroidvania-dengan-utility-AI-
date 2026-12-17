using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyWorldUI : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private RobotBrain brain;
    [SerializeField] private Enemy enemy;
    [SerializeField] private Health health;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text actionText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text distanceText;

    private Camera cam;
    private Vector3 initialScale;

    private void Awake()
    {
        cam = Camera.main;
        initialScale = transform.localScale;

        if (brain == null)
            brain = GetComponentInParent<RobotBrain>();

        if (enemy == null)
            enemy = GetComponentInParent<Enemy>();

        if (health == null)
            health = GetComponentInParent<Health>();
    }

    private void LateUpdate()
    {
        if (cam != null)
        {
            transform.rotation = cam.transform.rotation;
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }

        FixFlipping();

        UpdateHealth();

        UpdateDebugInfo();
    }

    private void FixFlipping()
    {
        float parentSign = 1f;
        Robot robot = brain != null ? (brain.GetComponent<Robot>() ?? brain.GetComponentInParent<Robot>()) : null;

        if (robot != null)
        {
            parentSign = robot.FacingDirection;
        }
        else if (enemy != null)
        {
            parentSign = enemy.FacingDirection;
        }
        else if (transform.parent != null)
        {
            parentSign = Mathf.Sign(transform.parent.lossyScale.x);
        }

        Vector3 scale = initialScale;
        // Jika parent menghadap ke kiri (FacingDirection < 0),
        // kita beri nilai negatif pada localScale.x UI agar (-1 * -1 = +1) skala World Space tetap positif.
        scale.x = Mathf.Abs(initialScale.x) * (parentSign < 0 ? -1f : 1f);
        transform.localScale = scale;
    }

    void UpdateHealth()
    {
        if (health == null || healthSlider == null)
            return;

        healthSlider.maxValue = health.maxHealth;
        healthSlider.value = health.health;
    }

    void UpdateDebugInfo()
    {
        // 1. Jika menggunakan Utility AI (RobotBrain)
        if (brain != null)
        {
            Robot robot = brain.GetComponent<Robot>() ?? brain.GetComponentInParent<Robot>();
            Transform target = null;
            float distance = -1f;

            if (robot != null)
            {
                target = robot.CurrentTarget ?? (robot.Sense != null ? robot.Sense.GetChaseTarget() : null);
                if (target != null)
                {
                    distance = Vector3.Distance(robot.transform.position, target.position);
                }
            }

            // Mendapatkan Status Serangan Pemain (isAttacking)
            bool isPlayerAttacking = false;
            if (target != null)
            {
                Player playerScript = target.GetComponent<Player>();
                if (playerScript != null)
                {
                    isPlayerAttacking = playerScript.isAttacking;
                }
            }
            string atkStatus = isPlayerAttacking ? "[ATK: YES]" : "[ATK: NO]";

            // Persentase HP Musuh (Konversi float agar tidak mengalami pembagian int -> 0)
            if (health == null)
                health = GetComponentInParent<Health>() ?? GetComponent<Health>();

            float hpPercent = 100f;
            if (health != null && health.maxHealth > 0)
            {
                hpPercent = ((float)health.health / (float)health.maxHealth) * 100f;
            }

            if (actionText != null) 
            {
                // Menampilkan Status Attack Pemain di Kiri Nama Aksi (contoh: "[ATK: YES] RobotDodgeAction (0.5m)")
                if (distance >= 0)
                    actionText.text = $"{atkStatus} {brain.currentActionName} ({distance:F1}m)";
                else
                    actionText.text = $"{atkStatus} {brain.currentActionName}";
            }

            if (distanceText != null)
            {
                distanceText.gameObject.SetActive(distance >= 0);
                if (distance >= 0) distanceText.text = $"Dist: {distance:F1}m";
            }

            if (scoreText != null)
            {
                scoreText.gameObject.SetActive(true);

                // Mengambil skor 4 aksi utama dan skor Dodge
                float scoreMelee = brain.GetActionScore("melee");
                float scoreRanged = brain.GetActionScore("ranged");
                float scoreChase = brain.GetActionScore("chase");
                float scorePatrol = brain.GetActionScore("patrol");
                float scoreDodge = brain.GetActionScore("dodge");

                if (scoreDodge >= 100f)
                {
                    // Saat Dodge ter-interupsi instan (skor >= 100)
                    scoreText.text = $"HP:{hpPercent:F0}% | DODGE:{scoreDodge:F0} (INTERRUPT!) | M:{scoreMelee:F2}";
                }
                else
                {
                    // Menampilkan HP% dan nilai skor murni masing-masing aksi tanpa persentase skor
                    scoreText.text = $"HP:{hpPercent:F0}% | M:{scoreMelee:F2} | R:{scoreRanged:F2} | C:{scoreChase:F2} | P:{scorePatrol:F2}";
                }
            }
        }
        // 2. Jika menggunakan FSM (Enemy)
        else if (enemy != null && enemy.StateMachine != null)
        {
            Transform target = enemy.CurrentTarget ?? (enemy.Sense != null ? enemy.Sense.GetChaseTarget() : null);
            float distance = -1f;
            if (target != null)
            {
                distance = Vector3.Distance(enemy.transform.position, target.position);
            }

            bool isPlayerAttacking = false;
            if (target != null)
            {
                Player playerScript = target.GetComponent<Player>();
                if (playerScript != null)
                {
                    isPlayerAttacking = playerScript.isAttacking;
                }
            }
            string atkStatus = isPlayerAttacking ? "[ATK: YES]" : "[ATK: NO]";
            
            if (health == null)
                health = GetComponentInParent<Health>() ?? GetComponent<Health>();

            float hpPercent = 100f;
            if (health != null && health.maxHealth > 0)
            {
                hpPercent = ((float)health.health / (float)health.maxHealth) * 100f;
            }

            if (actionText != null)
            {
                var currentState = enemy.StateMachine.CurrentState;
                string stateName = currentState != null ? currentState.GetType().Name.Replace("State", "") : "None";
                
                if (distance >= 0)
                    actionText.text = $"{atkStatus} {stateName} ({distance:F1}m)";
                else
                    actionText.text = $"{atkStatus} {stateName}";
            }

            if (distanceText != null)
            {
                distanceText.gameObject.SetActive(distance >= 0);
                if (distance >= 0) distanceText.text = $"Dist: {distance:F1}m";
            }

            if (scoreText != null)
            {
                scoreText.gameObject.SetActive(true);
                scoreText.text = $"HP: {hpPercent:F0}%";
            }
        }
    }
}