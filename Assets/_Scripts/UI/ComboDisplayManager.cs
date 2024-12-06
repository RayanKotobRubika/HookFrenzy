using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ComboDisplayManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _catchTimerText;
    [SerializeField] private Transform _comboDisplayContainer;
    [SerializeField] private float _keySpacing = 120f;
    [SerializeField] private Color _neutralColor;
    [SerializeField] private Color _successColor;
    [SerializeField] private Color _failColor;

    private float _autoDestroyTimer = -1f; 
    private readonly List<Key> _keyInstances = new List<Key>();

    private void Update()
    {
        if (!(_autoDestroyTimer > 0)) return;
        
        _autoDestroyTimer -= Time.deltaTime;

        if (!(_autoDestroyTimer <= 0)) return;
        
        _autoDestroyTimer = -1f;
        DestroyCurrentDisplay();
    }

    public void InitSequence(List<KeyCodeKeyPair> sequence)
    {
        _autoDestroyTimer = -1f;
        DestroyCurrentDisplay();

        foreach (KeyCodeKeyPair keyCodeKeyPair in sequence)
        {
            Key key = Instantiate(keyCodeKeyPair.KPrefab, _comboDisplayContainer.transform.position, Quaternion.identity,
                _comboDisplayContainer);
            key.Background.color = _neutralColor;
            _keyInstances.Add(key);
        }
    }

    public void UpdateComboDisplay(List<KeyCodeKeyPair> sequence, int index, bool isFail)
    {
        if (isFail || index == sequence.Count)
        {
            for (int i = 0; i < sequence.Count; i++)
            {
                Image img = _keyInstances[i].Background;
                img.color = isFail ? _failColor : _successColor;
            }

            _autoDestroyTimer = 1f;
            return;
        }
        
        for (int i = 0; i < sequence.Count; i++)
        {
            Image img = _keyInstances[i].Background;
            
            if (i < index)
            {
                img.color = _successColor;
            }
            else if (i == index)
            {
                img.color = _neutralColor;
            }
        }
    }

    public void UpdateCatchTimer(float timer)
    {
        if (timer == 0)
        {
            _catchTimerText.text = "00:00";
            return;
        }
        
        int seconds = Mathf.FloorToInt(timer) % 60;
        int milliseconds = Mathf.FloorToInt((timer % 1) * 100);

        _catchTimerText.text = $"{seconds:D2}:{milliseconds:D2}";
    }

    private void DestroyCurrentDisplay()
    {
        foreach (Key key in _keyInstances)
        {
            Destroy(key.gameObject);
        }
        _keyInstances.Clear();
        _catchTimerText.text = "CATCH";
    }
}
