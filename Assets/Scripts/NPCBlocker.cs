using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCBlocker : MonoBehaviour
{
    public bool blocked = false;
    public Canvas dialogueCanvas;
    public string[] dialogues = new string[5];
    public TextMeshProUGUI dialogueTextMeshPro;
    int actualDialogueState = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueTextMeshPro.text = dialogues[0];
        dialogueCanvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {   
        if(blocked)
        {
            Debug.Log("Blocked");
            dialogueCanvas.enabled = true;
        }
        if (Input.GetKeyDown(KeyCode.E) && blocked)
        {
            SwapDialogue();
        }
        if (!blocked) dialogueCanvas.enabled = false;
    }

    void SwapDialogue()
    {
        //bool actionPerformed = false;
        if(actualDialogueState == dialogues.Length -1) 
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);  // do zmiany
        if (dialogues.Length <= actualDialogueState + 1) return;
        else actualDialogueState++;
        dialogueTextMeshPro.text = dialogues[actualDialogueState];


        
    }

    void ResetDialogue()
    {
        dialogueTextMeshPro.text = dialogues[0];
        actualDialogueState = 0;
    }
}
