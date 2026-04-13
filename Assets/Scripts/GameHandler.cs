using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameHandler : MonoBehaviour
{
    [SerializeField] private Transform[] Back;
    [SerializeField]private float backSpeed = 0.5f;
    private bool stopBackMoving;

    private void Awake()
    {
        stopBackMoving = false;
        InitialzeBack(Back[0], 0);
        InitialzeBack(Back[1], 110);
    }
    private void Start()
    {
        Rocket.GetInstance().GameOverEvent += StopMovingBackScene;
    }
    private void StopMovingBackScene(object sender, EventArgs e)
    {
        stopBackMoving = true;
    }
    private void Update()
    {
        if (stopBackMoving) return;
        BackHandler(Back[0]);
        BackHandler(Back[1]);
    }
    private void InitialzeBack(Transform back,float YPosition)
    {
        back.position = new Vector3(back.position.x, YPosition, back.position.z);
    }
    private void BackHandler(Transform back)
    {
    back.position += new Vector3(0,-1,0) * backSpeed * Time.deltaTime;
    if (back.position.y <= -110 )
    {
        back.position = new Vector3(back.position.x,110 , back.position.z);
    }
    }
}
