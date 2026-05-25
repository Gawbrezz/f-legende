using UnityEngine;
// IMPORTANTE: Adicione essa linha para o novo sistema funcionar
using UnityEngine.InputSystem; 

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f; 
    private CharacterController controller;
    private Vector3 moveDirection;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // No Novo Input System, lemos o teclado/controle assim de forma direta:
        Vector2 inputVector = Vector2.zero;

        if (Keyboard.current != null)
        {
            // Lê as teclas WASD ou Setas automaticamente em um vetor 2D
            float moveX = (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f) - 
                          (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? 1f : 0f);
            
            float moveZ = (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed ? 1f : 0f) - 
                          (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed ? 1f : 0f);
            
            inputVector = new Vector2(moveX, moveZ);
        }

        // Aplica o movimento no plano 3D (X e Z)
        moveDirection = new Vector3(inputVector.x, 0f, inputVector.y).normalized;

        Vector3 finalVelocity = moveDirection * movementSpeed;
        controller.Move(finalVelocity * Time.deltaTime);
    }
}