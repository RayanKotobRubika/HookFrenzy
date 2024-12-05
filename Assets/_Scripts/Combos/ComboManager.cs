using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class ComboManager : MonoBehaviour
{
   public static ComboManager Instance { get; private set; }

   [SerializeField] private List<KeyCode> _possibleKeys;
   
   private List<KeyCode> _activeCombo = new List<KeyCode>();

   private int _currentInputIndex = 0;
   private bool _isComboActive = false;
   private float _timer;
   
   public TextMeshProUGUI qteDisplay;
   
   

   private void UpdateComboDisplay()
   {
      string display = "";
      for (int i = 0; i < _activeCombo.Count; i++)
      {
         if (i < _currentInputIndex)
         {
            display += "<color=green>" + _activeCombo[i] + "</color> ";
         }
         else
         {
            display += _activeCombo[i] + " ";
         }
      }
      qteDisplay.text = display;
   }

   private void Awake()
   {
      if (Instance != null && Instance != this) 
      { 
         Destroy(this);
         return;
      } 
      Instance = this;
   }

   private void Update()
   {
      if (!_isComboActive) return;

      UpdateComboDisplay();
      _timer -= Time.deltaTime;

      if (_timer <= 0)
      {
         FailCombo();
         return;
      }

      if (Input.anyKeyDown)
      {
         CheckInput();
      }
   }

   public void StartCombo(float timeToComplete, FishMovement fish)
   {
      _activeCombo = GenerateRandomCombo(10);
      _currentInputIndex = 0;
      _isComboActive = true;
      _timer = timeToComplete;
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
      
      // TODO
   }

   private void FailCombo()
   {
      Debug.Log("Combo Failed");
      _isComboActive = false;
      
      // TODO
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
