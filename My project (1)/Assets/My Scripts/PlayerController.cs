using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [Header("Player Comfiguration")] // cabeçalho
    [SerializeField] private float movementSpeed = 5f; 
    private CharacterController controller;
    private Vector3 direction;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
      float horizontal = Input.GetAxis("Horizontal");
      float vertical = Input.GetAxis("Vertical");
      float jump = Input.GetAxis("Jump");
      float Fire3 = Input.GetAxis("Fire3");
      
      
      direction = new Vector3(vertical, 0f, horizontal).normalized;

      controller.Move(direction * movementSpeed * Time.deltaTime);

    }
}