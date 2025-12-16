using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OwlMoving : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpForce = 12f;

    private Rigidbody2D rigb;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveRight = KeyCode.D;
    public KeyCode jumpKey = KeyCode.Space;
    // Start is called before the first frame update
    void Start()
    {
        rigb = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {   
        if(!enabled) return;
        float move = 0f;
        if (Input.GetKey(moveLeft))
            move = -1f;
        else if (Input.GetKey(moveRight))
            move = 1f;

        rigb.velocity = new Vector2(move * moveSpeed, rigb.velocity.y);

        if (Input.GetKeyDown(jumpKey))
        {
            rigb.velocity = new Vector2(rigb.velocity.x, jumpForce);
        }
    }
     public void StopMovement()
    {
        rigb.velocity = Vector2.zero;
    }
}
