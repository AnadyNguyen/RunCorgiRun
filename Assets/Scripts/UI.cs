using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    public TMP_Text ScoreText;
    public TMP_Text TimeText;
    public GameTimer GameTimer;
    
    public void SetScoreText(int score)
    {
        ScoreText.text = "Score: " + score;
    }

    public void ShowTime()
    {
        TimeText.text = GameTimer.GetTimeAsString();
    }
    
}