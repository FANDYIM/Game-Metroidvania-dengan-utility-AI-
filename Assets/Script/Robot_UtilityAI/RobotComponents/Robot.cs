using UnityEngine;

public class Robot : MonoBehaviour
{
    //variables
    public float FacingDirection{get; private set;} = 1;
    public Transform CurrentTarget {get; set;}
    public Transform arm;


    //Component
    public Rigidbody2D RB {get; private set;}
    public Animator Animation {get; private set;}
    public RobotConfig Config;
    public Robot_Sense Sense{get; private set;}
    public Robot_Combat Combat {get; private set;}
    public RobotBrain Brain {get; private set;}

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();
        Animation = GetComponent<Animator>();
        Sense = GetComponent<Robot_Sense>();
        Combat = GetComponent<Robot_Combat>();
        
        // Mempersiapkan Otak AI
        Brain = GetComponent<RobotBrain>();
        if (Brain == null) 
        {
            Brain = gameObject.AddComponent<RobotBrain>();
        }
    }

   public void Start()
   {
      Brain.Initialize(this);
   }
   
    private void Update()
    {
        if (DebugSettings.Instance != null && DebugSettings.Instance.Pause)
        {
            if (RB != null) RB.linearVelocity = Vector2.zero;
            // Evaluasi AI tetap berjalan saat Pause agar skor dan aksi di UI tetap ter-update
            // saat pemain mendekati/menjauhi musuh, tanpa musuh bergerak secara fisik.
            Brain.UpdateBrain();
            return;
        }

        Brain.UpdateBrain();
    } 

    private void FixedUpdate()
    {
        if (DebugSettings.Instance != null && DebugSettings.Instance.Pause)
        {
            if (RB != null) RB.linearVelocity = Vector2.zero;
            return;
        }

        Brain.FixedUpdateBrain();
    }

    public void OnAnimationFinished() => Brain.OnAnimationFinished();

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
        // Fungsi rotasi arm dinonaktifkan
    }
}
