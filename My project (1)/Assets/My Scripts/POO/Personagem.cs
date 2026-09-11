using UnityEngine;

public class Personagem : MonoBehaviour
{
   protected float velocidade;



   public virtual void Attack()
   {
      Debug.Log("Iniciou o personagem");
   }
}
