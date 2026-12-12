using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameFinishedUI : MonoBehaviour
{
    [SerializeField]private Button exitBtn;
    
    private void Start()
    {
        GameManager.Instance.GameFinished += OnGameFinished; 
        exitBtn.onClick.AddListener(() =>
        {
           Application.Quit();
        });
        gameObject.SetActive(false);
    }
    private void OnGameFinished()
    {
        if (gameObject.activeSelf) return;
        InputModeManager.instance.EnterUIMode();
        gameObject.SetActive(true);
    }
}
