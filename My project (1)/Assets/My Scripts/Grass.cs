using UnityEngine;

public class Grass : MonoBehaviour
{

   
   [SerializeField] ParticleSystem grassParticles;

   void Start()
   {
       
   }

   public void ParticleGrass()
   {
       grassParticles.Play(true);   
   }
    
    public void GetHit(int amount)
    {
        transform.localScale = new Vector3(1, 1, 1);

    }
}
