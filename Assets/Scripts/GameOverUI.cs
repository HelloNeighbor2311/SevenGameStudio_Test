using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField]private PlayerMovement player;
    [SerializeField]private Button retryBtn;
    
    private void Start()
    {
        player.OnGameOver += OnGameOverTriggered; 
        retryBtn.onClick.AddListener(() =>
        {
           SceneManager.LoadScene("Scene1"); 
        });
        gameObject.SetActive(false);
    }
    private void OnGameOverTriggered()
    {
        if (gameObject.activeSelf) return;
        InputModeManager.instance.EnterUIMode();
        gameObject.SetActive(true);
    }
}
