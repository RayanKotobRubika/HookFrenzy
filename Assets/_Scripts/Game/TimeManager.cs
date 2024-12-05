using System;
using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] private float _totalGameTime;
    private float _timer;

    [SerializeField] private TextMeshProUGUI _timeText;

    private void Start()
    {
        _timer = _totalGameTime;
    }

    private void Update()
    {
        if (_timer <= 0) return;
        
        _timer -= Time.deltaTime;
        
        int minutes = Mathf.FloorToInt(_timer / 60);
        int seconds = Mathf.FloorToInt(_timer % 60);
        _timeText.text = $"{minutes:00}:{seconds:00}";
        
        if (_timer <= 0)
        {
            GameManager.Instance.EndGame();
        }
    }
}
