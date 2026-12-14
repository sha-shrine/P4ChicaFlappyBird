using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    //create the variables for the game control
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;

    //awake is called before the start function
    void Awake()
    {
        //check if there is already an instance of GameControl
        if (instance == null)
        {
            //if not, set it to this
            instance = this;
        }
        //if there is, destroy this game object
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //check if the game is over and the player presses the space bar or clicks the mouse button
        if (gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            //reload the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void BirdDied()
    {
        //set the game over text to active
        gameOverText.SetActive(true);
        gameOver = true;
    }
}
