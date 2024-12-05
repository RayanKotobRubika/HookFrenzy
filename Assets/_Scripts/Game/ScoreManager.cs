using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score { get; private set; }

    [SerializeField] private TextMeshProUGUI _scoreText;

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
}
