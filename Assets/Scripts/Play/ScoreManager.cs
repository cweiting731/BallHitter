using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public BallSpawner ballSpawner;

    public int score = 0;
    public TMP_Text scoreText;
    public TMP_Text titleText;

    void Awake()
    {
        Instance = this;
        scoreText.text = "Score: " + score;
    }

    public void AddScore(int value)
    {
        score += value;
        scoreText.text = "Score: " + score;
        if (score >= 20)
        {
            ballSpawner.StopSpawning();
            ballSpawner.ClearBalls();
            titleText.text = "You Win!";
            scoreText.text = "Score: " + score + "\n(按下按鈕回到大廳)";
        }
        if (score <= -20)
        {
            ballSpawner.StopSpawning();
            ballSpawner.ClearBalls();
            titleText.text = "Game Over!";
            scoreText.text = "Score: " + score + "\n(按下按鈕回到大廳)";
        }
    }
}