using System;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameTimer GameTimer;
    public UI UI;

    private bool isGameRunning = false;

    public void Start()
    {
        UI.HideGameOverScreen();
        UI.ShowStartScreen();
    }

    public void Update()
    {
        if(isGameRunning) UI.ShowTime();
    }

    public void OnTimerFinished()
    {
        UI.ShowTime();
        isGameRunning = false;
        UI.ShowGameOverScreen();
    }

    public void OnPlayButtonClicked()
    {
        isGameRunning = true;
        UI.HideStartScreen();
        GameTimer.StartTimer(GameParameters.GameDurationInSeconds, OnTimerFinished);
    }
    
    public void OnPlayAgainButtonClicked()
    {
        isGameRunning = false;
    }
}
