using System.Collections;
using UnityEngine;
using TMPro;

public class Stage4Dialogue : MonoBehaviour
{
    public GameObject textbox;
    public TextMeshProUGUI dialogueText;
    public string[] dialogueLines;
    public float waitBeforeStart = 0.5f;

    private int currentLine = 0;
    private bool isDialogueActive = false;
    public static bool IsDialoguePlaying = false;

    void Start()
    {
        if (DataController.Instance.gameData.Stage4DialoguePlayed)
        {
            Debug.Log("Stage4 ´ë»ç ÀÌ¹Ì ºÃÀ¸¹Ç·Î ½ºÅµ");
            textbox.SetActive(false);
            dialogueText.gameObject.SetActive(false);
            return;
        }
        StartCoroutine(BeginDialogue());
    }

    IEnumerator BeginDialogue()
    {
        yield return new WaitForSeconds(waitBeforeStart);
        if (dialogueLines.Length > 0)
        {
            isDialogueActive = true;
            IsDialoguePlaying = true;
            textbox.SetActive(true);
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = dialogueLines[currentLine];
        }
    }

    void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(KeyCode.Space))
        {
            currentLine++;

            if (currentLine < dialogueLines.Length)
            {
                dialogueText.text = dialogueLines[currentLine];
            }
            else
            {
                EndDialogue();
            }
        }
    }

    void EndDialogue()
    {
        isDialogueActive = false;
        IsDialoguePlaying = false;
        textbox.SetActive(false);
        dialogueText.gameObject.SetActive(false);

        DataController.Instance.gameData.Stage4DialoguePlayed = true;
        DataController.Instance.SaveGameData();
    }
}
