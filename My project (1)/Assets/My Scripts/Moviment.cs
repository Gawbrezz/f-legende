using UnityEngine;

public class Moviment : MonoBehaviour
{
    [SerializeField] private int speed;
    Vector3 direction;
    
    void Start()
    {
        
    }

    
    void Update()
    {
         float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        transform.Translate(direction * horizontal * vertical * speed * Time.deltaTime);
    
    }
}
