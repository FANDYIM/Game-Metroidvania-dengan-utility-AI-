using UnityEngine;
using TMPro;

public class DamageIndicator : MonoBehaviour
{
    private TextMeshPro textMesh;
    private float floatSpeed = 2f;
    private float fadeSpeed = 2f;
    private Color textColor;

    void Awake()
    {
        // Menggunakan TextMeshPro 3D (Text - TextMeshPro)
        textMesh = GetComponent<TextMeshPro>();
    }

    public void SetDamage(int damageAmount)
    {
        if (textMesh != null)
        {
            textMesh.text = damageAmount.ToString();
            textColor = textMesh.color;
        }

        // Hancurkan objek ini otomatis setelah 1.5 detik
        Destroy(gameObject, 1.5f);
    }

    void Update()
    {
        // 1. Melayang ke atas
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // 2. Perlahan memudar (Fade Out)
        if (textMesh != null)
        {
            textColor.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = textColor;
        }
    }
}
