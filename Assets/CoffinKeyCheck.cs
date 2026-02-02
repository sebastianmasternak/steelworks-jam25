using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Unity.Collections.AllocatorManager;

public class CoffinKeyCheck : MonoBehaviour
{
    public bool hasKey = false;
    public ManageKeys manageKeys;
    public Canvas keyCanvas;
    public TextMeshProUGUI dialogueTextMeshPro;
    public string[] dialogues = new string[4];
    public bool playerOnCoffin = false;
    public int actualDialogueState = 0;
    public bool keyGathered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyCanvas.enabled = false;

    }

    // Update is called once per frame
    void Update()
    {
        dialogueTextMeshPro.text = dialogues[actualDialogueState];

        if (Input.GetKeyDown(KeyCode.E) && playerOnCoffin)
        {
            SwapDialogue();
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerOnCoffin = true;
            keyCanvas.enabled = true;
        }
        if(keyGathered)
        {
            keyCanvas.enabled = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerOnCoffin = false;
            keyCanvas.enabled = false;
        }
    }

    void SwapDialogue()
    {
        //bool actionPerformed = false;
        if (actualDialogueState == 3 && !keyGathered)
        {
            manageKeys.keysFound++;
            keyGathered = true;
            hasKey = false;
        } // do zmiany
        else if (actualDialogueState == 0)
        {
            if(hasKey)
            {
                actualDialogueState = 2;
            }
            if(!hasKey)
            {
                actualDialogueState = 1;
            }
        }
        else if (actualDialogueState == 2)
        {
            actualDialogueState = 3;
        }



    }
}
