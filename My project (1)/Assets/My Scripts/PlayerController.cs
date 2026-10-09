using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Player Configuration")]
    [SerializeField] private float vidaAtual;
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float attackCooldown = 0.8f;
    [SerializeField] private float runSpeed = 10f;
    private float manaAtual = 50;

    [Header("Ataque - Dano")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] public ParticleSystem particles;
    private bool isAttack = false;
    
    [Header("Morte")]
    [SerializeField] private float restartDelay = 2.5f;
    

    private CharacterController controller;
    private Vector3 direction;
    private Animator animator;
    private float nextAttack;
    private bool isDead;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
    }

    void Update()
    {
        if (isDead) return;

        Move();
        
       if (Input.GetButtonDown("Fire1") && !isAttack)
       {
           Attack();
       }

    }

    private void Attack()
    {
        isAttack = true;
        animator.SetTrigger("IsAttack");
        particles.Play();
        nextAttack = Time.time + attackCooldown;
            
        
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

        controller.Move(direction * movementSpeed * Time.deltaTime);
        
        if (Input.GetButton("Fire3"))
        {
            controller.Move(direction * runSpeed * Time.deltaTime);
            

            

            if (direction.magnitude >= 0.1f)
            {
                animator.SetBool("IsRun", true);
            }
            else
            {
                animator.SetBool("IsRun", false);
            }

        }
    }

    // Chamado via Animation Event no clipe de ataque, no frame exato do golpe
    public void DealDamage()
    {
        Debug.Log("DealDamage chamado!");
        Collider[] hits = Physics.OverlapSphere(attackPoint.position, attackRadius, enemyLayer);
        Debug.Log($"Hits encontrados: {hits.Length}");
        foreach (Collider hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            damageable?.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        vidaAtual -= amount;
        Debug.Log($"Player tomou {amount} de dano. Vida atual: {vidaAtual}");

        if (vidaAtual <= 0)
            Die();
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    private void Die()
    {
        isDead = true;

        animator.SetBool("isWalk", false);
        animator.SetTrigger("Death");

        Invoke(nameof(RestartScene), restartDelay);
    }

    private void RestartScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}