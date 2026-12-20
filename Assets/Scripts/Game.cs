using System;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameTimer GameTimer;
    public UI UI;
    public BeerPlacer BeerPlacer;
    public BonePlacer BonePlacer;
    public MoonshinePlacer MoonshinePlacer;
    public PillPlacer PillPlacer;
    public Corgi Corgi;
    public Music Music;
    public Sounds Sounds;
    
    private bool isGameRunning = false;

    public void Start()
    {
        UI.HideGameOverScreen();
        UI.ShowStartScreen();
        Music.PlayMenuMusic();
    }

    public void Update()
    {
        if(isGameRunning) UI.ShowTime();
    }

    public bool IsPlaying()
    { 
        return isGameRunning;
    }

    public void OnTimerFinished()
    {
        UI.ShowTime();
        isGameRunning = false;
        UI.ShowGameOverScreen();
        StopPlacers();
        Music.PlayMenuMusic();
    }

    public void OnPlayButtonClicked()
    {
        UI.HideStartScreen();
        Sounds.PlayPoopSound();
        InitializeGame();
    }
    
    public void OnPlayAgainButtonClicked()
    {
        UI.HideGameOverScreen();
        Sounds.PlayPoopSound();
        InitializeGame();
    }

    private void StartPlacers()
    {
        BeerPlacer.StartPlacing();
        BonePlacer.StartPlacing();
        MoonshinePlacer.StartPlacing();
        PillPlacer.StartPlacing();
    }
    
    private void StopPlacers()
    {
        BeerPlacer.StopPlacing();
        BonePlacer.StopPlacing();
        MoonshinePlacer.StopPlacing();
        PillPlacer.StopPlacing();
    }


    public void InitializeGame()
    {
        isGameRunning = true;
        GameTimer.StartTimer(GameParameters.GameDurationInSeconds, OnTimerFinished);
        StartPlacers();
        ScoreKeeper.ResetScore();
        UI.ResetScore();
        Corgi.Reset();
        Music.PlayGameMusic();
    }
}
