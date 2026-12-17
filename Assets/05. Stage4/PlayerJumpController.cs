using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerJumpController : MonoBehaviour
{
    public float walkSpeed = 6.0f;
    public float runSpeed = 10.0f;
    public float jumpForce = 7.0f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    private Animator animator;

    private Rigidbody2D rigid;
    private bool isGrounded = false;
    private bool canJump = false;

    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Stage4Dialogue.IsDialoguePlaying)
        {
            rigid.linearVelocity = new Vector2(0, rigid.linearVelocity.y);
            animator.SetBool("isWalking", false);
            return;
        }
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        rigid.linearVelocity = new Vector2(moveX * moveSpeed, rigid.linearVelocity.y);

        if (moveX != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            canJump = true;
        }
        animator.SetBool("isWalking", moveX != 0);
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);

        if (canJump)
        {
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.x, jumpForce);
            canJump = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Destroy"))
        {
            SceneManager.LoadScene("FailEnding"); // 실패 씬 이름에 맞게 변경!
        }
        else if (collision.CompareTag("Goal"))
        {
            SceneManager.LoadScene("SuccessEnding");
        }
    }
}
