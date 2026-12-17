
using UnityEngine;

public class Enemy : MonoBehaviour
{
    //variables
    public float FacingDirection{get; private set;} = 1;
    public Transform CurrentTarget {get; set;}
    public Transform arm;


    //Component
    public Rigidbody2D RB {get; private set;}
    public Animator Animation {get; private set;}
    public EnemyConfig Config;
    public Enemy_Sense Sense{get; private set;}
    public Enemy_Combat Combat {get; private set;}
    public StateMachine StateMachine {get; private set;}

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Animation = GetComponent<Animator>();
        StateMachine = new StateMachine();
        Sense = GetComponent<Enemy_Sense>();
        Combat = GetComponent<Enemy_Combat>();
    }

   public void Start()
   {
      StateMachine.Initialize(new PatrolState(this));
   }
    private void Update() 
    {
        if (DebugSettings.Instance != null && DebugSettings.Instance.Pause)
        {
            if (RB != null) RB.linearVelocity = Vector2.zero;
            // Update State FSM tetap berjalan saat Pause agar nama state di UI tetap ter-update
            // saat pemain mendekati/menjauhi musuh, tanpa musuh bergerak secara fisik.
            StateMachine.CurrentState?.Update();
            return;
        }

        StateMachine.CurrentState?.Update();
    }

    private void FixedUpdate()
    {
        if (DebugSettings.Instance != null && DebugSettings.Instance.Pause)
        {
            if (RB != null) RB.linearVelocity = Vector2.zero;
            return;
        }

        // Transisi Global: Menghindar dari serangan pemain
        // Berlaku di semua state kecuali saat sedang Dodge, RangedAttack, atau StompAttack
        if (StateMachine.CurrentState is not DodgeState 
            && StateMachine.CurrentState is not RangedAttackState)
        {
            Transform target = Sense.GetChaseTarget();
            if (target != null)
            {
                // Jangan menghindar jika pemain sudah berada dalam jarak melee (jarak dekat)
                if (!Sense.IsInMeleeRange(target))
                {
                    Player playerScript = target.GetComponent<Player>();
                    if (playerScript != null && playerScript.isAttacking)
                    {
                        StateMachine.ChangeState(new DodgeState(this));
                        return; // Jangan lanjutkan update state saat ini
                    }
                }
            }
        }

        StateMachine.CurrentState?.FixedUpdate();
    }

    public void OnAnimationFinished() => StateMachine.CurrentState?.OnAnimationFinished();

    public void FaceTarget(Transform target)
    {
        float offset = target.position.x - transform.position.x;

        int direction = offset > 0 ? 1 : -1;
        if(direction != FacingDirection)
            Flip();
    }

    public void Flip()
    {
        FacingDirection = FacingDirection * -1;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * FacingDirection;
        transform.localScale = scale;
    }

    public void AimAtTarget()
    {
        if(CurrentTarget == null || arm == null)
            return;

        Vector3 direction = CurrentTarget.position - arm.position;
        
        // Sesuaikan arah X berdasarkan FacingDirection karena parent (Enemy) membalik localScale X saat menghadap kiri
        float angle = Mathf.Atan2(direction.y, direction.x * FacingDirection) * Mathf.Rad2Deg;

        // Tambahkan offset 90 derajat jika gambar sprite lengannya menghadap ke bawah (down) secara default
        angle += 90f;

        // Gunakan localRotation karena rotasi dilakukan di dalam parent yang orientasi dan skalanya berubah
        arm.localRotation = Quaternion.Euler(new Vector3(0, 0, angle));

        // Pastikan skala Y pada arm tetap positif (berjaga-jaga jika kode sebelumnya sempat mengubahnya menjadi negatif)
        arm.localScale = new Vector3(Mathf.Abs(arm.localScale.x), Mathf.Abs(arm.localScale.y), arm.localScale.z);
    }
}
