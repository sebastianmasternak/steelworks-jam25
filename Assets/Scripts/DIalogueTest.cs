using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DIalogueTest : MonoBehaviour
{
    public Canvas dialogueCanvas;
    public string[] dialogues = new string[5];
    public TextMeshProUGUI dialogueTextMeshPro;
    int actualDialogueState = 0;
    bool active = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueTextMeshPro.text = dialogues[0];
        dialogueCanvas.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && active)
        {
            SwapDialogue();
        }
        if(!active) dialogueCanvas.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        // Support detection by tag OR by presence of a CharacterController component on the entering object.
        if (other.CompareTag("Player"))
        {
          

            if (dialogueCanvas != null)
                dialogueCanvas.enabled = true;

            active = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            if (dialogueCanvas != null)
                dialogueCanvas.enabled = false;
            ResetDialogue();

            active = false;
        }
    }

    void SwapDialogue()
    {
        bool actionPerformed = false;

        if (actualDialogueState == dialogues.Length - 1) {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        } 
        if(dialogues.Length <= actualDialogueState + 1) return;
        else actualDialogueState++;
        dialogueTextMeshPro.text = dialogues[actualDialogueState];


      /*  if (actualDialogueState == 0 && dial > 1 && !actionPerformed)
        {
            dialogueTextMeshPro.text = dialogueText1;
            actualDialogueState = 1;
            actionPerformed = true;
        }
       
        if (actualDialogueState == 1 && numberOfDialogueStates > 2 && !actionPerformed)
        {
            dialogueTextMeshPro.text = dialogueText2;
            actualDialogueState = 2;
            actionPerformed = true;
        }
        if (actualDialogueState == 2 && numberOfDialogueStates > 3 && !actionPerformed)
        {
            dialogueTextMeshPro.text = dialogueText3;
            actualDialogueState = 3;
            actionPerformed = true;
        }
       
        if (actualDialogueState == 3 && numberOfDialogueStates > 4 && !actionPerformed)
        {
            dialogueTextMeshPro.text = dialogueText1;
            actualDialogueState = 4;
            actionPerformed = true;
        }
       */
    }

    void ResetDialogue()
    {
        dialogueTextMeshPro.text = dialogues[0];
        actualDialogueState = 0;
    }
}
