using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D playerBody;
    public float moveSpeed = 10f;
    public float jumpForce = 10f;
    private float moveX;
    private bool OnGround;
    public LayerMask groundLayer; // Assigned in Unity GUI.
    public BoxCollider2D GroundCollider; // Assigned in Unity GUI.


    void Start()
    {
        playerBody = GetComponent<Rigidbody2D>();
        OnGround = true;
    }

    // Update is called once per frame
    void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.UpArrow) && OnGround)
        {
            playerBody.velocity = new Vector2(playerBody.velocity.x, jumpForce); // Add an initial y velocity to the player.
            OnGround = false;
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (groundLayer == (1 << collision.gameObject.layer)) // Check if the objects are on the same layer (3, Ground) using bitmasks.
        {
            // GroundLayer will always be layer 3, or bitmask 8.
            OnGround = true;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
       if (groundLayer == (1 << collision.gameObject.layer))
        {
            OnGround = false;
        }
    }

    void FixedUpdate()
    {
        playerBody.velocity = new Vector2(moveX * moveSpeed, playerBody.velocity.y);
    }
}
