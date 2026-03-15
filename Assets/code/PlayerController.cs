using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private Rigidbody rb;
    private float Movementx;
    private float Movementy;
    // Start is called before the first frame update
    void Start()
    {
     rb = GetComponent <Rigidbody> (); 
    }

    
    void OnMove(InputValue MovementValue)
    {
       Vector2 MovementVector = MovementValue.Get<Vector2>();


       Movementx = MovementVector.x;
       Movementy = MovementVector.y;
    }
    
    void FixedUpdate()
    {
         Vector3 Movement = new Vector3(Movementx, 0.0f, Movementy);

        rb.AddForce(Movement);
        
    }

} 
