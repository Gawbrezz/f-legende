using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Configuration")]
    [SerializeField] private float vidaAtual;
    [SerializeField] private float movementSpeed = 5f;
    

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
        float jump = Input.GetAxis("Jump");
        float Fire3 = Input.GetAxis("Fire3");

        direction = new Vector3(horizontal, jump, vertical).normalized;
        controller.Move(direction * movementSpeed * Time.deltaTime);

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, targetAngle, 0f), Time.deltaTime * movementSpeed);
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