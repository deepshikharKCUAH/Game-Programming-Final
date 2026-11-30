using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Player Health UI
// Blame: Deepshikhar KC
public class PlayerHealth : MonoBehaviour
{

    public float time = 0.0f;
    public float health = 1.0f;
    public float decay = 0.5f;
    public float damage = 0.1f;
    public float healing_amount = 0.1f;

    private Text uiText;

    private Scene scene;

    // Start is called before the first frame update
    void Start()
    {
        uiText = GetComponent<Text>();
        scene = SceneManager.GetActiveScene();
    }

    // Update is called once per frame
    void Update()
    {
        if(time > 2.0f && health > 0.0f)
        {
            if(health > 0.0f && (scene.name != "Level1"))
            {
                health -= decay;
            }


                time = 0.0f; // Reset decay timer
        }
        else
        {
            time += Time.deltaTime;
            uiText.text = "BATTERY = " + (health * 100).ToString("F1") + "%";
            if (health <= 0.0f)
            {
                GameObject player = GameObject.FindWithTag("Player");
                Destroy(player);
                uiText.text = "GAME OVER";
            }
            if (time > 4.0f)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            }
        }
        if (health >= 0.79)
        {
            uiText.color = Color.green;
        }
        else if (health >= 0.39)
        {
            uiText.color = Color.yellow;
        }
        else
        {
            uiText.color = Color.red;
        }
    }

    public void Damage()
    {
        health -= damage;
    }

    public void Heal()
    {
        health += healing_amount;
    }
}
