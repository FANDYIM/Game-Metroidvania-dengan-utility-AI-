using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health targetHealth;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image healthFillImage;

    [Header("Settings")]
    [SerializeField] private bool followTarget = true;
    [SerializeField] private Vector3 offset = new Vector3(0, 2f, 0);
    [SerializeField] private bool smoothTransition = true;
    [SerializeField] private float smoothSpeed = 5f;

    private float targetFillAmount = 1f;

    private void Start()
    {
        if (targetHealth != null)
        {
            UpdateHealthBarImmediate();
        }
    }

    private void OnEnable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnDamaged += HandleHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnDamaged -= HandleHealthChanged;
        }
    }

    private void LateUpdate()
    {
        // Mengikuti posisi musuh/robot jika merupakan Floating World-Space HealthBar
        if (followTarget && targetHealth != null)
        {
            transform.position = targetHealth.transform.position + offset;
        }

        // Animasi pengisian/pengurangan nilai bar secara halus (Smooth Lerp)
        if (smoothTransition)
        {
            if (healthSlider != null)
            {
                healthSlider.value = Mathf.Lerp(healthSlider.value, targetFillAmount, Time.deltaTime * smoothSpeed);
            }
            if (healthFillImage != null)
            {
                healthFillImage.fillAmount = Mathf.Lerp(healthFillImage.fillAmount, targetFillAmount, Time.deltaTime * smoothSpeed);
            }
        }
    }

    private void HandleHealthChanged(Vector2 sourcePos)
    {
        UpdateHealthBar();
    }

    public void SetTarget(Health newHealth)
    {
        if (targetHealth != null)
        {
            targetHealth.OnDamaged -= HandleHealthChanged;
        }

        targetHealth = newHealth;

        if (targetHealth != null)
        {
            targetHealth.OnDamaged += HandleHealthChanged;
            UpdateHealthBarImmediate();
        }
    }

    private void UpdateHealthBar()
    {
        if (targetHealth == null || targetHealth.maxHealth <= 0) return;

        targetFillAmount = Mathf.Clamp01((float)targetHealth.health / targetHealth.maxHealth);

        if (!smoothTransition)
        {
            if (healthSlider != null) healthSlider.value = targetFillAmount;
            if (healthFillImage != null) healthFillImage.fillAmount = targetFillAmount;
        }
    }

    private void UpdateHealthBarImmediate()
    {
        if (targetHealth == null || targetHealth.maxHealth <= 0) return;

        targetFillAmount = Mathf.Clamp01((float)targetHealth.health / targetHealth.maxHealth);

        if (healthSlider != null)
        {
            healthSlider.value = targetFillAmount;
        }

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = targetFillAmount;
        }
    }
}
