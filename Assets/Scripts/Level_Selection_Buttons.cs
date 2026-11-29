using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


// Good YT video about how to fix scaling issues with UI: https://youtu.be/MzXIRSHhhx4?si=YHU_pp0dpgqD1163
// In game preview use WXGA (1366x768) for your scaling

public class Level_Selection_Buttons : MonoBehaviour
{
    public void MoveToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

}