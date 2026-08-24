using UnityEngine;
using UnityEngine.AI;
using System;
using System.Collections;

public interface IDamageable
{
    void TakeDamage(float amount);
}

[RequireComponent(typeof(NavMeshAgent))]
public class Enemie : MonoBehaviour, IDamageable
{
    [Header("Atributos")]
    [SerializeField] private float vidaMaxima = 50f;
    [SerializeField] private float speed;

    [Header("Ataque")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 5f;

    private float vida;
    private bool isAttack;
    private bool isDead;
    private float attackTimer;

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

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

        vida = vidaMaxima;
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;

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

        if (animator != null)
            animator.SetBool("isWalk", true);
    }

    private void EnterAttackState()
    {
        if (!isAttack)
        {
            isAttack = true;
            attackTimer = attackCooldown; // ataca imediatamente ao entrar no range
        }
        agent.isStopped = true;

        if (animator != null)
            animator.SetBool("isWalk", false);

        FaceTarget();
    }

    private void Attack()
    {
        if (animator != null)
            animator.SetTrigger("Attack1");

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
        isAttack = false;
        agent.isStopped = true;

        if (animator != null)
        {
            animator.SetBool("isWalk", false);
            animator.SetTrigger("Death");
        }

        if (col != null)
            col.enabled = false;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        // Reseta posição e estado
        agent.Warp(spawnPosition);
        transform.rotation = spawnRotation;

        vida = vidaMaxima;
        isDead = false;
        isAttack = false;
        attackTimer = 0f;

        if (col != null)
            col.enabled = true;

        agent.isStopped = false;

        if (animator != null)
        {
            animator.ResetTrigger("Death");
            animator.ResetTrigger("Attack1");
            animator.SetBool("isWalk", false);
            animator.Play("Idle"); // troque "Idle" pelo nome exato do state de Idle no seu Animator
        }
    }
}