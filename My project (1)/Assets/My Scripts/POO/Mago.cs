using UnityEngine;

public class Mago : Personagem 
{
    void Start()
    {
        velocidade = 8f; 
    }

    public override void Attack()
    {
            Debug.Log("Personagem Atacou");
        
    }
}
