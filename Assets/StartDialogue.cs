using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartDialogue : MonoBehaviour
{
    public GameObject textbox;                            // 대화창 UI 패널
    public TextMeshProUGUI dialogueText;                  // TMP 텍스트
    public string[] dialogueLines;                        // 대사들
    public string[] allClearedDialogueLines;
    public float waitBeforeStart = 0.5f;                  // 시작 대기 시간
    public static bool IsDialoguePlaying = false;

    private int currentLine = 0;
    private bool isDialogueActive = false;

    private string nextSceneName = "";

    private LineManager lineManager;                      // LineManager 참조

    void Start()
    {
        lineManager = FindObjectOfType<LineManager>();
        SwitchDialogueUI(false);

        var data = DataController.Instance.gameData;

        /*
        if (SceneManager.GetActiveScene().name == "Stage4" && data.Stage4DialoguePlayed)
        {
            Debug.Log("Stage4: 실패 후 재시작, 대사 스킵!");
            return;
        }*/
        if (SceneManager.GetActiveScene().name == "Stage1" ||
    SceneManager.GetActiveScene().name == "Stage2" ||
    SceneManager.GetActiveScene().name == "Stage3")
        {
            StartDialogue.IsDialoguePlaying = false;
        }

        bool stage1 = data.Stage1Clear;
        bool stage2 = data.Stage2Clear;
        bool stage3 = data.Stage3Clear;

        bool allCleared = stage1 && stage2 && stage3;
        bool anyCleared = stage1 || stage2 || stage3;

        // 모든 스테이지 클리어
        if (allCleared && allClearedDialogueLines.Length > 0)
        {
            Debug.Log("모든 스테이지 클리어됨. 축하 대사 출력!");
            dialogueLines = allClearedDialogueLines;
            StartCoroutine(BeginDialogue());
            return;
        }

        // 일부만 클리어
        if (anyCleared &&
       SceneManager.GetActiveScene().name != "Stage1" &&
       SceneManager.GetActiveScene().name != "Stage2" &&
       SceneManager.GetActiveScene().name != "Stage3")
        {
            Debug.Log("일부 스테이지 클리어됨. 다이얼로그 생략!");
            return;
        }

        // 아무것도 클리어 안 했을 때
        Debug.Log("처음 시작. 기본 대사 출력!");
        StartCoroutine(BeginDialogue());
    }

    IEnumerator BeginDialogue()
    {
        yield return new WaitForSeconds(waitBeforeStart);
        if (dialogueLines.Length > 0)
        {
            isDialogueActive = true;
            IsDialoguePlaying = true;
            SwitchDialogueUI(true);

            if (lineManager != null)
                lineManager.enabled = false; // 선긋기 중지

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

                // 대사가 끝난 후 바로 씬 전환 (nextSceneName이 지정되어 있으면)
                if (!string.IsNullOrEmpty(nextSceneName))
                {
                    SceneManager.LoadScene(nextSceneName);
                }
            }
        }
    }

    void AdvanceDialogue()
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

    void EndDialogue()
    {
        SwitchDialogueUI(false);
        isDialogueActive = false;
        IsDialoguePlaying = false;

        if (lineManager != null)
            lineManager.enabled = true; // 다시 선긋기 가능
    }

    void SwitchDialogueUI(bool state)
    {
        textbox.SetActive(state);
        dialogueText.gameObject.SetActive(state);
    }

    public void StartCustomDialogue(string[] lines, string sceneToLoad = "")
    {
        StopAllCoroutines();
        dialogueLines = lines;
        currentLine = 0;
        nextSceneName = sceneToLoad;
        StartCoroutine(BeginDialogue());
    }


}