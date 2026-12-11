using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Configuration")]
    [SerializeField] private float vidaAtual;
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float RunSpeed = 8;
    [SerializeField] private float StaminaMax = 100;
    [SerializeField] private float StaminaAtual = 100;
    [SerializeField] private float PerdaporSegundo = 20;
    [SerializeField] private float GanhoporSegundo = 10;
    

    [Header("Ataque")]
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private Transform hitbox;
    [Range(0.1f, 1f)] 
    [SerializeField] private float hitRange = 0.5f;
    
    [SerializeField] private Collider[] hitinfo;
    [SerializeField] private LayerMask hitMask;
    private bool isAttack = false;
    [SerializeField] private int amountDamage;
    

    private CharacterController controller;
    private Vector3 direction;
    private Animator animator;
    private float nextAttack;
    

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
    }

    void Update()
    {
        

        Move();
        
       if (Input.GetButtonDown("Fire1") && !isAttack)
       {
           StartAttack();
       }

    }

    private void StartAttack()
    {
        isAttack = true;
        animator.SetTrigger("IsAttack");
    }

    public void Attack()
    {
       
        particles.Emit(1);
        
        hitinfo = Physics.OverlapSphere(hitbox.position, hitRange, hitMask);
        
            foreach (Collider col in hitinfo)
            {
                col.gameObject.SendMessage("GetHit", amountDamage, SendMessageOptions.DontRequireReceiver);
                col.gameObject.SendMessage("ParticleGrass", SendMessageOptions.DontRequireReceiver);
            }
        
        
    }

   
    public void AttackDone()
    {
       
        isAttack = false;
    }

    private void Move()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        direction = new Vector3(horizontal, 0, vertical).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift) && StaminaAtual > 20 && direction.magnitude > 0;

        float velocidadeAtual = movementSpeed;

        if (isRunning)
        {
            velocidadeAtual = RunSpeed;
            StaminaAtual -= PerdaporSegundo * Time.deltaTime;
        }
        else
        {
            velocidadeAtual = movementSpeed;
            StaminaAtual += GanhoporSegundo * Time.deltaTime;
            
        }

        StaminaAtual = Mathf.Clamp(StaminaAtual, 20, StaminaMax);

       
        controller.Move(direction * velocidadeAtual * Time.deltaTime);

        
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, targetAngle, 0f), Time.deltaTime * 10f);

            animator.SetBool("isWalk", true);
            
        }
        else
        {
            animator.SetBool("isWalk", false);
            
        }
    }

    

    private void OnDrawGizmosSelected()
    {
        if (hitbox != null)
        {
            Gizmos.color = Color.purple;
            Gizmos.DrawWireSphere(hitbox.position, hitRange);
        }
    }

    

    

   
}