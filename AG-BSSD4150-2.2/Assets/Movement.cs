using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{

    [SerializeField]
    private float speed = 5.0f; //speed of car

    [SerializeField]
    private float jumpForce = 2.0f; //speed of car

    private bool grounded = true;
    private Rigidbody2D rb2d; //holder for rigidboy, accessible between multiple functions


    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>(); //retrieve the RB2D component once only
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        float h = Input.GetAxisRaw("Horizontal"); //only testing for right and left arrow
        float v = Input.GetAxisRaw("Vertical"); //only testing for up and down arrow
        Vector2 movement = rb2d.linearVelocity;
        if (h != 0)
        {
            movement.x = h*speed;
        }
        if (v != 0 && grounded)
        {
            movement.y = v*jumpForce;
        }
        rb2d.linearVelocity = movement;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        grounded = false;
    }
}
