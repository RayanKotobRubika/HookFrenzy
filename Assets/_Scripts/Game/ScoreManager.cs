using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score { get; private set; }

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _highScoreEndText;
    [SerializeField] private TextMeshProUGUI _scoreEndText;
    

    private void Start()
    {
        Score = 0;
        UpdateText();
    }

    public void IncrementScore(int amount)
    {
        Score += amount;
        UpdateText();
    }

    private void UpdateText()
    {
        _scoreText.text = Score.ToString();
    }

    public void UpdateHighScore()
    {
        float highScore = PlayerPrefs.GetInt("HighScore");
        if (highScore < Score)
            PlayerPrefs.SetInt("HighScore", Score);
        _highScoreEndText.text = PlayerPrefs.GetInt("HighScore").ToString();
        _scoreEndText.text = Score.ToString();
    }

    public void ResetScore()
    {
        Score = 0;
        UpdateText();
    }
}
