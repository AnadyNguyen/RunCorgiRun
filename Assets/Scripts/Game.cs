using System;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameTimer GameTimer;
    public UI UI;

    public void Update()
    {
        
    }

    public void OnStartButtonClicked()
    {
        GameTimer.StartTimer(GameParameters.GameDurationInSeconds, OnTimerFinished);
    }

    public void OnTimerFinished()
    {
        print("game over");
    }
    
}
