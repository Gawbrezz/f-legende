using UnityEngine;
using UnityEngine.Video;

public class Entidade : MonoBehaviour
{
    
    protected string nome;
    protected float vida;
    protected string tipo;
    protected float força;

    public virtual void Atacar()
    {
        Debug.Log("Atacou");
    }
    
    public virtual void Defender()
    {
        Debug.Log("Defendeu");
    }
}
