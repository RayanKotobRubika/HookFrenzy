using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public UIManager UI;
    public CameraMovement Camera;
    public FishSpawner FishSpawn;
    public TimeManager TimeHandler;
    public ScoreManager ScoreHandler;
    public bool InputLocked { get; private set; }
    public bool InGame { get; private set; }
    public bool InMainMenu { get; private set; }
    private bool _isPaused = false;
    public float TimesUpMenuTime = 5f;
    private float _timesUpMenuTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this);
            return;
        } 
        Instance = this;
        InputLocked = false;
        InGame = false;
        InMainMenu = true;
        _timesUpMenuTimer = -1f;
    }

    private void Start()
    {
        UI.HideAllMenus();
        UI.MainMenuUI.SetActive(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && InGame)
        {
            if (_isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
        
        if (InMainMenu && Input.GetKeyDown(KeyCode.Space))
            StartGame();

        if (_timesUpMenuTimer > 0)
        {
            _timesUpMenuTimer -= Time.deltaTime;
            if (_timesUpMenuTimer <= 0)
            {
                UI.HideAllMenus();
                InputLocked = true;
                InGame = false;
                ScoreHandler.UpdateHighScore();
                Camera.StartTransition(false);
            }
        }
    }

    public void StartGame()
    {
        InMainMenu = false;
        UI.HideAllMenus();
        ScoreHandler.ResetScore();
        
        AudioManager.Instance.PlayMusic("MainTheme");
        
        Camera.StartTransition(true);
        InputLocked = true;
    }

    public void StartPlaying()
    {
        InputLocked = false;
        UI.HideAllMenus();
        
        TimeHandler.ResetTimer();
        FishSpawn.InitialFishSpawn();
        
        UI.InGameUI.SetActive(true);
        InGame = true;
    }
    
    public void EndGame()
    {
        InputLocked = true;
        InGame = false;
        ScoreHandler.UpdateHighScore();
        
        AudioManager.Instance.MusicSource.Stop();
        AudioManager.Instance.PlaySFX("Finished");
        
        UI.EndScreen.SetActive(true);
        _timesUpMenuTimer = TimesUpMenuTime;
    }

    public void DisplayScore()
    {
        AudioManager.Instance.PlaySFX("Score");
        FishSpawn.DespawnAllFish();
        UI.ScoreScreen.SetActive(true);
    }

    public void GoBackToMenu()
    {
        InputLocked = true;
        InGame = false;
        UI.HideAllMenus();
        UI.MainMenuUI.SetActive(true);
        InMainMenu = true;
    }

    public void MainMenuFromPause()
    {
        ResumeGame();
        SceneManager.LoadScene("MainScene");
    }
    
    public void ResumeGame()
    {
        AudioManager.Instance.MusicSource.UnPause();
        UI.HideAllMenus();
        UI.PauseMenuUI.SetActive(false);
        UI.InGameUI.SetActive(true);
        Time.timeScale = 1f;
        _isPaused = false;
        InputLocked = false;
    }

    private void PauseGame()
    {
        AudioManager.Instance.MusicSource.Pause();
        UI.HideAllMenus();
        UI.PauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        _isPaused = true;
        InputLocked = true;
    }

    public void QuitApplication()
    {
        Application.Quit();
    }
}
