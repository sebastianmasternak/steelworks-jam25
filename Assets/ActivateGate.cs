using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ActivateGate : MonoBehaviour
{
    private bool activated = false;
    public int actualDialogueState = 0;
    public string[] dialogues = new string[2];
    public Canvas gateCanvas;
    public TextMeshProUGUI dialogueTextMeshPro;
    public ManageKeys manageKeys;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueTextMeshPro.text = dialogues[actualDialogueState];
        gateCanvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (activated)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                SwapDialogue();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && manageKeys.keysFound >=2)
        {
            activated = true;
            gateCanvas.enabled = true;
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            activated = false;
            gateCanvas.enabled = false;
        }

    }

    void SwapDialogue()
    {
        if (actualDialogueState == 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

        }
       
    }
}
