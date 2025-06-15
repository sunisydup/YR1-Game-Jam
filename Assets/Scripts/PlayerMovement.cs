using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float movespeed;
    public bool canmove;
    public Transform orientation;

    public float groundDrag;

    float Hmove;
    float Vmove;

    public float playerheight;
    public LayerMask WhatsGround;
    public bool grounded;

    Vector3 moveDir;

    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void myinput()
    {
        Hmove = Input.GetAxisRaw("Horizontal");
        Vmove = Input.GetAxisRaw("Vertical");
    }

    private void MovePlayer()
    {
       
        
            moveDir = orientation.forward * Vmove + orientation.right * Hmove;

            rb.AddForce(moveDir.normalized * movespeed);
        
        
    }

    // Update is called once per frame
    void Update()
    {
        myinput();

        //Grounded Check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerheight * 0.5f + 0.2f, WhatsGround);

        // handle drag
       

      

        //movespeed = Mathf.Clamp(movespeed, 0, 7);
    }
}
