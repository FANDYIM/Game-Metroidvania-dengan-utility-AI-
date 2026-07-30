using System;
using UnityEngine;

public class Health : MonoBehaviour
{

    public event Action<Vector2> OnDamaged;
    public event Action<Vector2> OnDeath;


    public int health;
    public int maxHealth;

    [Header("Damage Indicator FX")]
    public GameObject damageTextPrefab; // Masukkan prefab teks ke sini
    public Vector3 textOffset = new Vector3(0, 1.5f, 0); // Muncul di atas kepala

    private void Start()
    {
        health = maxHealth;
    }

    public void ChangeHealth(int amount, Vector2 sourcePosition)
    {
        health += amount;

        if(health > maxHealth)
            health = maxHealth;

        else if(health <= 0)
            OnDeath?.Invoke(sourcePosition);

        else if (amount < 0)
        {
            OnDamaged?.Invoke(sourcePosition);

            // Memunculkan Floating Text Damage
            if (damageTextPrefab != null)
            {
                // Spawn teks di atas karakter
                GameObject textObj = Instantiate(damageTextPrefab, transform.position + textOffset, Quaternion.identity);
                
                // Ambil script DamageIndicator dan set angkanya (diubah ke positif agar tidak ada tanda minus)
                DamageIndicator indicator = textObj.GetComponent<DamageIndicator>();
                if (indicator != null)
                {
                    indicator.SetDamage(Mathf.Abs(amount));
                }
            }
        }
    }
}
