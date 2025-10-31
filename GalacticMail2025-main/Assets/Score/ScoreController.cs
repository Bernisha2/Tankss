using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;  
using TMPro;

public class ScoreController : MonoBehaviour
{
    public static ScoreController Instance;
    public TextMeshProUGUI player1ScoreText;  
    public TextMeshProUGUI player2ScoreText;   
    public TextMeshProUGUI winText;           

    public int player1Score = 0;
    public int player2Score = 0;

    private int winningScore = 100;

    void Start()
    {
        Instance = this;
        UpdateScoreText();
        winText.text = ""; 
    }

    public void AddScoreToPlayer1(int points)
    {
        player1Score += points;
        UpdateScoreText();
        CheckForWin();
    }

    public void AddScoreToPlayer2(int points)
    {
        player2Score += points;
        UpdateScoreText();
        CheckForWin();
    }

    void UpdateScoreText()
    {
        player1ScoreText.text = "Player 1: " + player1Score;
        player2ScoreText.text = "Player 2: " + player2Score;
    }

    void CheckForWin()
    {
        if (player1Score >= winningScore)
        {
            winText.text = "Player 1 Wins!";
            Time.timeScale = 0; 
        }
        else if (player2Score >= winningScore)
        {
            winText.text = "Player 2 Wins!";
            Time.timeScale = 0;  
        }
    }
}
