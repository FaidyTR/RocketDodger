using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuHandler : MonoBehaviour
{
   public void OnPlayBtnPress()
    {
        LoadScene.Load(LoadScene.Scene.GameScene);
    }
    public void OnQuitBtnPress()
    {
        Application.Quit();
    }
}
