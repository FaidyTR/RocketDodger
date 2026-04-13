using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField]private GameObject GameOverBack;
    [SerializeField] private TextMeshProUGUI WaveTxt;
    private void Awake()
    {
        GameOverBack.SetActive(false);
    }
    private void Start()
    {
        Rocket.GetInstance().GameOverEvent += ShowGameOverMenu;
    }
    private void ShowGameOverMenu(object sender, System.EventArgs e)
    {
        WaveTxt.text = Level.GetInstance().wave.ToString() ;
        GameOverBack.SetActive(true);
    }
    public void RestartGame()
    {
        LoadScene.Load(LoadScene.Scene.GameScene);
    }
    public void BackToMainMenu()
    {
        LoadScene.Load(LoadScene.Scene.MenuScene);
    }




}
