using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환을 위한 네임스페이스

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 6.0f;
    public float runSpeed = 10.0f;
    private Animator animator;

    private float moveSpeed;
    private Rigidbody2D rigid;
    private Vector2 moveDirection;
    private bool canChangeScene = false; // 씬 전환 가능 여부
    private string targetSceneName = ""; // 전환할 씬 이름 저장
    private DataController datacontroller; // DataController 참조

    private string currentTriggerTag = "";     // 현재 닿아 있는 오브젝트 태그
    private bool waitingForSceneChange = false; // 대사 끝났는지 여부


    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        datacontroller = DataController.Instance; // DataController 인스턴스 참조
    }

    void Update()
    {
        if (StartDialogue.IsDialoguePlaying)  // 대화 중이면 조작 불가
        {
            moveDirection = Vector2.zero;
            animator.SetBool("isWalking", false);
            return;
        }
       
        float moveX = Input.GetAxisRaw("Horizontal");
        moveDirection = new Vector2(moveX, 0).normalized;
        moveSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (moveX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);
            animator.SetBool("isWalking", true);  // 걷기 시작
        }
        else
        {
            animator.SetBool("isWalking", false); // 걷기 정지
        }

        // 스페이스바 눌렀을 때 대사 시작 or 씬 전환
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 대사가 끝난 후라면 씬 전환
            if (waitingForSceneChange && !StartDialogue.IsDialoguePlaying)
            {
                SceneManager.LoadScene(targetSceneName);
            }
            // 대사가 아직 시작되지 않았다면 → 대사 시작
            else if (!string.IsNullOrEmpty(currentTriggerTag) && !StartDialogue.IsDialoguePlaying)
            {
                if (currentTriggerTag == "Game1")
                {
                    StartDialogueWithLines(new string[] {
                    "이 말은 내가 정말 아끼는 벨이야.",
                    "이름을 내가 지어줬어."
                }, "Stage1");
                }
                else if (currentTriggerTag == "Game2")
                {
                    StartDialogueWithLines(new string[] {
                    "내가 살고 있는 초록 지붕의 집 퍼즐 액자야.",
                    "우리 커스버트 가족의 소중한 공간이야.","한 번 맞춰볼래?"
                }, "Stage2");
                }
                else if (currentTriggerTag == "Game3")
                {
                    StartDialogueWithLines(new string[] {
                    "이건 내가 처음 길러본 꽃이야.",
                    "향기롭지 않니?","물을 주고 햇빛을 쐬게 해야 돼!"
                }, "Stage3");
                }
            }
        }
    }


    void FixedUpdate()
    {
        if (StartDialogue.IsDialoguePlaying)
            return;
        // 실제 이동 처리
        rigid.MovePosition(rigid.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    }

    // 트리거에 닿았을 때 씬 전환 가능하도록 설정
    void OnTriggerEnter2D(Collider2D other)
    {
        if (datacontroller.gameData.Stage1Clear && other.CompareTag("Game1") ||
            datacontroller.gameData.Stage2Clear && other.CompareTag("Game2") ||
            datacontroller.gameData.Stage3Clear && other.CompareTag("Game3"))
        {
            currentTriggerTag = "";
            return;
        }

        if (other.CompareTag("Game1") || other.CompareTag("Game2") || other.CompareTag("Game3"))
        {
            currentTriggerTag = other.tag;
        }
        if (other.CompareTag("Game4") &&
        datacontroller.gameData.Stage1Clear &&
        datacontroller.gameData.Stage2Clear &&
        datacontroller.gameData.Stage3Clear)
        {
            Debug.Log("Stage1~3 클리어 완료 → Stage4로 이동!");
            SceneManager.LoadScene("Stage4");
        }
    }


    void StartDialogueWithLines(string[] lines, string sceneName)
    {
        StartDialogue dialogue = FindObjectOfType<StartDialogue>();
        if (dialogue != null)
        {
            targetSceneName = sceneName;
            waitingForSceneChange = true;
            dialogue.StartCustomDialogue(lines);
        }
    }



    // 트리거에서 벗어났을 때 씬 전환 불가능하도록 설정
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Game1") || other.CompareTag("Game2") || other.CompareTag("Game3"))
        {
            currentTriggerTag = "";
            waitingForSceneChange = false;
            targetSceneName = "";
        }
    }

}
