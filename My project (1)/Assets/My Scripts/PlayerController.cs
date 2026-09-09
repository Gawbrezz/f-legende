using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Cameras")]
    [SerializeField] private CinemachineCamera topDownCamera;
    [SerializeField] private CinemachineCamera horizontalCamera; // CamB
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    [Header("Player Configuration")]
    [SerializeField] private float vidaAtual;
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float attackCooldown = 0.8f;

    [Header("Ataque - Dano")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private LayerMask enemyLayer;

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

        if (Input.GetButtonDown("Fire1") && Time.time >= nextAttack)
        {
            animator.SetTrigger("IsAttack");
            nextAttack = Time.time + attackCooldown;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("CamTrigger")) return;

        topDownCamera.Priority = activePriority;      
        horizontalCamera.Priority = inactivePriority; 
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("CamTrigger")) return;

        topDownCamera.Priority = inactivePriority;    
        horizontalCamera.Priority = activePriority;   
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