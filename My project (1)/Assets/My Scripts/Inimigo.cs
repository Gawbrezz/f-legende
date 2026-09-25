using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class Inimigo : Entidade
{
    
    void Start()
    {
        nome = "Goblin";
        tipo = "Criatura hostil";
        vida = 35;
        força = 7;
    }

    void Update()
    {
        Atacar();
        Defender();
    }


    public override void Atacar()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            {
             Debug.Log(nome + " Atacou");
            }
        return;
    }

    public override void Defender()
    {
        if (Input.GetKeyDown(KeyCode.S))
            {
            Debug.Log(nome + " Defendeu");
            }
        return;
    }
    

}
