using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public static event Action isSceneLoad;

    public void SceneLoad(string sceneName) // โหลด scene ตามชื่อ scene
    {
        SceneManager.LoadScene(sceneName);
        if (isSceneLoad != null)
        {
            isSceneLoad.Invoke();
        }
    }

    public void CloseGame() // ออกเกม
    {
        Application.Quit();
        Debug.Log("QuitGame");
    }

}
