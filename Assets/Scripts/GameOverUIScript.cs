using System;
using UnityEngine;

public class GameOverUIScript : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void OnRestartButton()
    {
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.Instance.RestartLevel();
    }

    public void OnMainMenuButton()
    {
        //Cursor.lockState = CursorLockMode.Locked;
    }
}
