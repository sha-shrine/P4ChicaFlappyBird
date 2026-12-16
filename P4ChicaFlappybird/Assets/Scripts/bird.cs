using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bird : MonoBehaviour
{

    //create the variables for the bird
    private Rigidbody2D rb2d;
    public float upForce = 190F;
    private bool isDead = false;
    private Animator anim;
    public AudioClip flap;
    public AudioClip die;

    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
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
                //play the flap animation
                anim.SetTrigger("Flap");
                //play the flap sound
                PlaySound(flap);
            }
        }
    }

    void OnCollisionEnter2D()
    {
        //im going to call the BirdDied function from the GameControl script when the bird collides with an object
        rb2d.velocity = Vector2.zero;
        //Set the bird to dead and stop its movement
        isDead = true;
        //play the die animation
        anim.SetTrigger("Die");
        //call the BirdDied function from the GameControl script
        GameControl.instance.BirdDied();
        //play the die sound
        PlaySound(die);
    }

    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}