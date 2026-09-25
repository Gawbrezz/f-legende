using System.Collections.Generic;
using UnityEngine;

public class Protagonista : Entidade
{

    void Start()
    {
        nome = "Link";
        tipo = "Guerreiro";
        vida = 100;
        força = 10;
    }

    void Update()
    {
        Atacar();
        Defender();
    }
    
    
    public override void Atacar()
    {
        if (Input.GetButtonDown("Fire3"))
            {
            Debug.Log(nome + " Atacou");
            }

        return;
    }

    public override void Defender()
    {
        if (Input.GetButtonDown("Fire1"))
            {
            Debug.Log(nome + " Defendeu");
            }

        return;
    }
}
