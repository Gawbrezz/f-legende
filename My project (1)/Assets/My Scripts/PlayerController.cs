using UnityEngine;
using UnityEngine.LowLevelPhysics2D;



public class PlayerController : MonoBehaviour
{
    [Header("Player Configuration")] // cabeçalho
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float attackCooldown = 0.8f;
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
      float horizontal = Input.GetAxis("Horizontal");
      float vertical = Input.GetAxis("Vertical");
      float jump = Input.GetAxis("Jump"); // space
      float Fire3 = Input.GetAxis("Fire3"); // shift
      
      
      direction = new Vector3(horizontal, jump, vertical).normalized;

      if (direction.magnitude >= 0.1f)
      {
         float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; //graus 
         //radianos: transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * movementSpeed);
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

    
}