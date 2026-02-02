using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // jeśli chcesz ładować sceny

public class ButtonHandler : MonoBehaviour
{
    [Header("UI Panels")] public GameObject creditsPanel;
    public GameObject menuPanel;

    [Header("Button Type Flags")] public bool isCreditsButton = false;
    public bool isQuitButton = false;
    public bool isMenuButton = false;

    // Ta metoda będzie wywoływana przez przycisk (OnClick w Inspectorze)
    public void OnButtonClick()
    {
        if (isCreditsButton)
        {
            ShowCredits();
        }
        else if (isMenuButton)
        {
            ShowMenu();
        }
        else if (isQuitButton)
        {
            QuitGame();
        }
    }

    private void ShowCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);
        if (menuPanel != null) menuPanel.SetActive(false);
    }

    private void ShowMenu()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    private void QuitGame()
    {
        Debug.Log("Quit game...");
        Application.Quit();

    }
}