using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [Header("Player Comfiguration")] // cabeçalho
    [SerializeField] private float movementSpeed = 5f; 
    private CharacterController controller;
    private Vector3 direction;
    private GridBrushBase.RotationDirection rotationDirection;

    void Start()
    {
        controller = GetComponent<CharacterController>();
       
        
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
          Quaternion targetRotation = Quaternion.LookRotation(direction);
          
          transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * movementSpeed);
          
          controller.Move(direction * movementSpeed * Time.deltaTime);

      }

      
      

    }
}