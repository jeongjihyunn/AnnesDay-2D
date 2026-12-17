using UnityEngine;

public class FlowerController : MonoBehaviour
{
    public float walkSpeed = 6.0f;
    public float runSpeed = 10.0f;

    private float moveSpeed;
    private Rigidbody2D rigid;
    private Vector2 moveDirection;

    public SpriteRenderer playerSpriteRenderer; // SpriteRenderer
    public Sprite[] playerSprites;              // 사용할 스프라이트들
    public int[] scoreThresholds;               // 각 스프라이트 변경 기준 점수

    private int currentSpriteIndex = -1;

    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        playerSpriteRenderer = GetComponent<SpriteRenderer>();

        // 경고: 조건 배열과 스프라이트 수 일치 검사
        if (scoreThresholds.Length != playerSprites.Length)
        {
            Debug.LogWarning("scoreThresholds와 playerSprites의 길이가 다릅니다!");
        }
    }

    void Update()
    {
        if (StartDialogue.IsDialoguePlaying)
        {
            moveDirection = Vector2.zero;  // 움직임 초기화
            return;
        }
        float moveX = Input.GetAxisRaw("Horizontal");
        moveDirection = new Vector2(moveX, 0).normalized;
        moveSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (moveX != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);

        UpdatePlayerImageByScore();
    }

    void FixedUpdate()
    {
        if (StartDialogue.IsDialoguePlaying)
            return;
        // 이동 위치 계산
        Vector2 targetPosition = rigid.position + moveDirection * moveSpeed * Time.fixedDeltaTime;

        // X 좌표를 -11 ~ 11 범위로 제한
        targetPosition.x = Mathf.Clamp(targetPosition.x, -10f, 10f);

        // 이동 적용
        rigid.MovePosition(targetPosition);
    }

    void UpdatePlayerImageByScore()
    {
        int score = FlowerManager.instance.score;
        int selectedIndex = 0;

        for (int i = 0; i < scoreThresholds.Length; i++)
        {
            if (score >= scoreThresholds[i])
                selectedIndex = i;
        }

        if (selectedIndex != currentSpriteIndex)
        {
            ChangePlayerImage(selectedIndex);
            currentSpriteIndex = selectedIndex;
        }
    }

    void ChangePlayerImage(int index)
    {
        if (index >= 0 && index < playerSprites.Length)
        {
            playerSpriteRenderer.sprite = playerSprites[index];
        }
    }
}
