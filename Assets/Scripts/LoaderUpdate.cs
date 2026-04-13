using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoaderUpdate : MonoBehaviour
{
    private float timer;
    public float delayTime;

    private void Awake()
    {
        timer = 0;
    }

    private void Update()
    {
        CallTargetScene();

    }

    private void CallTargetScene()
    {
        if (LoadScene.GetTargetScene() == LoadScene.Scene.GameScene) { delayTime = 1.5f; }
        else if (LoadScene.GetTargetScene() == LoadScene.Scene.MenuScene) { delayTime = .5f; }
        if (timer >= delayTime)
        {
            LoadScene.LoadTargetScene();
        }
        else { timer += Time.deltaTime; }

    }
}
