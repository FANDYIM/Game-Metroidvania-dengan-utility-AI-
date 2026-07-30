using UnityEngine;
using System.Collections.Generic;

public abstract class UtilityAction : MonoBehaviour
{
    [Header("Action Info")]
    public string actionName;
    
    [Tooltip("Skor dasar aksi ini jika tidak ada scorer, atau skor bonus tambahan")]
    public float baseScore = 0f;
    
    // Daftar pertimbangan (scorers) untuk aksi ini
    protected List<UtilityScorer> scorers = new List<UtilityScorer>();
    
    protected Robot robot;

    public virtual void Initialize(Robot robot)
    {
        this.robot = robot;
        // Ambil semua scorer yang menempel pada GameObject aksi ini
        scorers = new List<UtilityScorer>(GetComponents<UtilityScorer>());
    }

    // Menghitung total skor aksi ini
    public virtual float EvaluateScore()
    {
        float totalScore = baseScore;

        if (scorers.Count == 0) return totalScore;

        // Menggunakan sistem perkalian (multiplication). 
        // Jika salah satu syarat wajib bernilai 0, maka aksi ini otomatis gagal (skor 0).
        float scoreMultiplier = 1f;
        foreach (var scorer in scorers)
        {
            float score = scorer.GetScore(robot);
            scoreMultiplier *= score;

            // Optimasi: jika ada scorer yang mutlak 0, batalkan hitung yang lain
            if (scoreMultiplier == 0) return 0; 
        }

        return totalScore + scoreMultiplier;
    }

    // Dipanggil saat aksi ini terpilih untuk dieksekusi
    public virtual void Enter() {}
    
    // Dipanggil setiap frame selama aksi ini berjalan
    public virtual void UpdateAction() {}
    public virtual void FixedUpdateAction() {}
    
    // Dipanggil saat animasi aksi selesai
    public virtual void OnAnimationFinished() {}

    // Dipanggil saat berganti ke aksi lain
    public virtual void Exit() {}
    
    // Memberitahu Brain apakah aksi ini sudah selesai dan boleh diganti
    public virtual bool IsFinished() { return false; }

    // Apakah aksi ini boleh dihentikan di tengah jalan oleh aksi lain yang skornya lebih tinggi?
    public virtual bool CanBeInterrupted() { return true; }
}
