using UnityEngine;


enum EnemyState
{
    IDLE,
    ALERT,
    EXPLORE,
    PATROL,
    FOLLOW,
    FURY
}





public class GameManager : MonoBehaviour
{

    [Header("Slime AI")]
    [SerializeField] public Transform[] wayPoints;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}