using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartStageDialogue : MonoBehaviour
{
    public GameObject textbox;
    public TextMeshProUGUI dialogueText;
    public string[] dialogueLines;
    public float waitBeforeStart = 0.5f;

    private int currentLine = 0;
    private bool isDialogueActive = false;
    private LineManager lineManager;

    void Start()
    {
        lineManager = FindObjectOfType<LineManager>();
        if (lineManager != null)
            lineManager.enabled = false;
        StartCoroutine(BeginDialogue());
    }

    IEnumerator BeginDialogue()
    {
        yield return new WaitForSeconds(waitBeforeStart);
        if (dialogueLines.Length > 0)
        {
            isDialogueActive = true;
            textbox.SetActive(true);
            dialogueText.text = dialogueLines[currentLine];
        }
    }

    void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(KeyCode.Space))
        {
            currentLine++;
            if (currentLine < dialogueLines.Length)
                dialogueText.text = dialogueLines[currentLine];
            else
                EndDialogue();
        }
    }

    void EndDialogue()
    {
        textbox.SetActive(false);
        isDialogueActive = false;

        if (lineManager != null)
            lineManager.enabled = true;
    }
}
