using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class ComboManager : MonoBehaviour
{
   public static ComboManager Instance { get; private set; }

   [SerializeField] private ScoreManager _scoreManager;
   [SerializeField] private ComboDisplayManager _comboDisplayManager;

   [SerializeField] private List<KeyCode> _possibleKeys;
   
   private List<KeyCode> _activeCombo = new List<KeyCode>();

   private int _currentInputIndex = 0;
   private Fish _fish;
   private bool _isComboActive = false;
   private float _timer;

   private void Awake()
   {
      if (Instance != null && Instance != this) 
      { 
         Destroy(this);
         return;
      }
      
      Instance = this;

      _activeCombo = new List<KeyCode>();
      _fish = null;
   }

   private void Update()
   {
      if (!_isComboActive) return;

      _comboDisplayManager.UpdateComboDisplay(_activeCombo, _currentInputIndex);
      _timer -= Time.deltaTime;

      if (_timer <= 0)
      {
         FailCombo();
         return;
      }

      if (Input.anyKeyDown && !Input.GetKeyDown(KeyCode.Mouse0))
      {
         CheckInput();
      }
   }

   public void StartCombo(Fish fish)
   {
      _activeCombo = GenerateRandomCombo(fish.ComboLength);
      _currentInputIndex = 0;
      _isComboActive = true;
      _fish = fish;
      _timer = fish.ComboTime;
   }
   
   private void CheckInput()
   {
      if (Input.GetKeyDown(_activeCombo[_currentInputIndex]))
      {
         _currentInputIndex++;
         if (_currentInputIndex >= _activeCombo.Count)
         {
            CompleteCombo();
         }
      }
      else
      {
         FailCombo();
      }
   }

   private void CompleteCombo()
   {
      Debug.Log("Combo Completed");
      _isComboActive = false;
      
      _scoreManager.IncrementScore(_fish.SuccessScore);
      
      _fish.Destroy();
      _fish = null;
   }
    
   private void FailCombo()
   {
      Debug.Log("Combo Failed");
      _isComboActive = false;
      
      _fish.Destroy();
      _fish = null;
   }
   
   private List<KeyCode> GenerateRandomCombo(int length)
   {
      List<KeyCode> sequence = new List<KeyCode>();

      for (int i = 0; i < length; i++)
      {
         sequence.Add(_possibleKeys[Random.Range(0, _possibleKeys.Count)]);
      }

      return sequence;
   }
}
