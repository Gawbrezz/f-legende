using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
     [SerializeField] private float = movementSpeed;
     
     private CharacterController = controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    
    void Update()
    {
        
    }
}
