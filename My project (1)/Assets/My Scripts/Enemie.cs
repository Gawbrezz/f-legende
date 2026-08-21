using UnityEngine;
using UnityEngine.AI;
using System;

public interface IDamageable
{
    void TakeDamage(float amount);
}

[RequireComponent(typeof(NavMeshAgent))]
public class Enemie : MonoBehaviour, IDamageable
{
    [Header("Atributos")]
    [SerializeField] private float vida;
    [SerializeField] private float speed;

    [Header("Ataque")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Morte")]
    [SerializeField] private float destroyDelay = 3f;

    private bool isAttack;
    private bool isDead;
    private float attackTimer;

    private Transform playerTransform;
    private NavMeshAgent agent;
    private IDamageable playerDamageable;
    private Animator animator;
    private Collider col;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        col = GetComponent<Collider>();
        agent.speed = speed;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerDamageable = player.GetComponent<IDamageable>();

            if (playerDamageable == null)
                Debug.LogWarning("O Player não implementa IDamageable — o inimigo não vai conseguir causar dano.");
        }
        else
        {
            Debug.LogWarning($"Player não encontrado pela tag em {gameObject.name}");
        }
    }

    void Update()
    {
        if (isDead) return;
        if (playerTransform == null || agent == null || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= attackRange)
            EnterAttackState();
        else
            EnterChaseState();

        if (isAttack)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                Attack();
                attackTimer = 0f;
            }
        }
    }

    private void EnterChaseState()
    {
        isAttack = false;
        agent.isStopped = false;
        agent.SetDestination(playerTransform.position);
    }

    private void EnterAttackState()
    {
        if (!isAttack)
        {
            isAttack = true;
            attackTimer = attackCooldown; // ataca imediatamente ao entrar no range
        }
        agent.isStopped = true;
        FaceTarget();
    }

    private void Attack()
    {
        // animator.SetTrigger("IsAttack"); // ative quando tiver o trigger de ataque configurado no Animator do inimigo
        playerDamageable?.TakeDamage(attackDamage);
    }

    private void FaceTarget()
    {
        Vector3 direction = (playerTransform.position - transform.position);
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        vida -= amount;
        if (vida <= 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
        agent.isStopped = true;

        if (animator != null)
            animator.SetTrigger("Death");

        if (col != null)
            col.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}