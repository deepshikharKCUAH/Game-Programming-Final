using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Blame - Deepshikhar KC


public class NextLevel : MonoBehaviour
{
    private Scene scene;
    private int level;

    private void Start()
    {
        scene = SceneManager.GetActiveScene();

        if(scene.name == "Level1")
        {
            level = 2;
        }
        else if(scene.name == "Level2")
        {
            level = 3;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(level == 2)
            {
                SceneManager.LoadScene("Level2");
            }
            else if (level == 3)
            {
                SceneManager.LoadScene("Level3");
            }
        }
    }
}
