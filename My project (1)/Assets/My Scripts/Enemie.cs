using UnityEngine;
using System; 

public class Enemie : MonoBehaviour
{
    [Header("Atributos")]
    [SerializeField] private float vida;
    [SerializeField] private float speed;
    private bool isAttack; 
    
    
    private Transform playerTransform;
    private UnityEngine.AI.NavMeshAgent agent;

    
    
    void Start()
    {
      agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

      GameObject player = GameObject.FindWithTag("Player");

      if (player != null)
      {
        playerTransform = player.transform;
      }        
    }

    
    
    void Update()
    {
        if (playerTransform != null)
        {
            agent.SetDestination(playerTransform.position);
        }
    }
}
