using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject InGameUI;
    public GameObject MainMenuUI;
    //public GameObject PauseMenuUI;
    public GameObject EndScreen;
    public GameObject ScoreScreen;

    public void HideAllMenus()
    {
        InGameUI.SetActive(false);
        MainMenuUI.SetActive(false);
        //PauseMenuUI.SetActive(false);
        EndScreen.SetActive(false);
        ScoreScreen.SetActive(false);
    }
}
