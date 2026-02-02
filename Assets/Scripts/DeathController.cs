using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool activated = false;
    public Canvas deathCanvas;


    void Start()
    {
        deathCanvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(activated)
        {
            deathCanvas.enabled = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    
}
