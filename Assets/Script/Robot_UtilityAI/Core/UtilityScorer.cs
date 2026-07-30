using UnityEngine;

// Scorer mengevaluasi satu aspek spesifik (misal: Jarak, atau HP) 
// lalu mengubahnya menjadi skor 0-1 menggunakan AnimationCurve.
public abstract class UtilityScorer : MonoBehaviour
{
    [Header("Scorer Settings")]
    [Tooltip("Kurva yang memetakan nilai input (0-1) ke skor (0-1)")]
    [SerializeField] protected AnimationCurve responseCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Tooltip("Bobot kepentingan scorer ini")]
    [SerializeField] protected float weight = 1f;

    [Header("Debug Info (Read-Only)")]
    public float lastRawInput;
    public float lastNormalizedInput;
    public float lastScore;

    // Nilai mentah dari sensor (misal jarak dalam meter, atau persentase HP)
    protected abstract float GetRawInput(Robot robot);

    // Mengembalikan skor akhir (0 hingga 1) dikali weight
    public float GetScore(Robot robot)
    {
        lastRawInput = GetRawInput(robot);
        lastNormalizedInput = NormalizeInput(lastRawInput);
        
        // Mengevaluasi kurva berdasarkan input yang dinormalisasi
        float score = responseCurve.Evaluate(lastNormalizedInput);
        lastScore = Mathf.Clamp01(score) * weight;
        
        return lastScore;
    }

    // Normalisasi nilai mentah menjadi rentang 0-1 (wajib di-override jika nilai max bukan 1)
    protected virtual float NormalizeInput(float rawInput)
    {
        return Mathf.Clamp01(rawInput);
    }
}
