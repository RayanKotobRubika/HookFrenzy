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

   [SerializeField] private List<KeyCodeKeyPair> _possibleKeys;
   
   private List<KeyCodeKeyPair> _activeCombo = new List<KeyCodeKeyPair>();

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

      _activeCombo = new List<KeyCodeKeyPair>();
      _fish = null;
   }

   private void Update()
   {
      if (!_isComboActive) return;
      
      _timer -= Time.deltaTime;
      _comboDisplayManager.UpdateCatchTimer(_timer);

      if (_timer <= 0)
      {
         _timer = 0;
         FailCombo();
         return;
      }

      if (Input.anyKeyDown && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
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
      _comboDisplayManager.InitSequence(_activeCombo);
   }
   
   private void CheckInput()
   {
      if (Input.GetKeyDown(_activeCombo[_currentInputIndex].KCode))
      {
         _currentInputIndex++;
         PlayRightSFX();
         _comboDisplayManager.UpdateComboDisplay(_activeCombo, _currentInputIndex, false);
         
         if (_currentInputIndex < _activeCombo.Count) return;
         
         CompleteCombo();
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

      Vector3 fishPos = _fish.transform.position;
      Vector3 VFXPos = new Vector3(fishPos.x + _fish.Offset.x, fishPos.y + _fish.Offset.y, fishPos.z + _fish.Offset.z);
      Instantiate(_fish.CatchVFX, VFXPos, Quaternion.identity, _fish.VFXParent);
      
      _fish.Destroy();
      _fish = null;
   }
    
   private void FailCombo()
   {
      AudioManager.Instance.PlaySFX("Fail");
      _comboDisplayManager.UpdateComboDisplay(_activeCombo, _currentInputIndex, true);
      Debug.Log("Combo Failed");
      _isComboActive = false;
      
      _fish.Destroy();
      _fish = null;
   }
   
   private List<KeyCodeKeyPair> GenerateRandomCombo(int length)
   {
      List<KeyCodeKeyPair> sequence = new List<KeyCodeKeyPair>();

      for (int i = 0; i < length; i++)
      {
         sequence.Add(_possibleKeys[Random.Range(0, _possibleKeys.Count)]);
      }

      return sequence;
   }

   private void PlayRightSFX()
   {
      switch (_currentInputIndex)
      {
         case 0 or 1:
            AudioManager.Instance.PlaySFX("1");
            break;
         case 2 or 3:
            AudioManager.Instance.PlaySFX("2");
            break;
         case 4 or 5:
            AudioManager.Instance.PlaySFX("3");
            break;
         case 6 or 7 or 8:
            AudioManager.Instance.PlaySFX("4");
            break;
         default:
            AudioManager.Instance.PlaySFX("5");
            break;
      }
   }
}
