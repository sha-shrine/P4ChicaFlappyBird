using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bird : MonoBehaviour
{

    //create the variables for the bird
    private Rigidbody2D rb2d;
    public float upForce = 190F;
    private bool isDead = false;
    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //check if the bird is dead
        if (isDead == false)
        {

            //check if the player presses the space bar or clicks the mouse button
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                //make the bird jump
                rb2d.velocity = Vector2.zero;
                rb2d.AddForce(new Vector2(0, upForce));
            }
        }


        void OnCollisionEnter2D()
        {
            //Set the bird to dead and stop its movement
            isDead = true;
        }
    }
}
    