using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static  class LoadScene 
{
    public enum Scene
    {
        GameScene,
        MenuScene,
        LoadingScene
    }
    private static Scene TargetScene;
    public static void Load(Scene scene)
    {
        SceneManager.LoadScene(Scene.LoadingScene.ToString());
        TargetScene = scene;
    }
    public static void LoadTargetScene()
    {
        SceneManager.LoadScene(TargetScene.ToString());
    }
    public static Scene GetTargetScene()
    {
        return TargetScene;
    }
}
