using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TMP_Text scoreText;

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        score += amount;

        if (score < 0)
        {
            score = 0;
        }

        UpdateScoreText();
        Debug.Log("目前分數：" + score);
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}