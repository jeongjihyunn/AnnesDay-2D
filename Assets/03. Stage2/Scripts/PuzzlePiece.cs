using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzlePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private Transform targetObject; // 목표 오브젝트
    public static bool locked;

    public RectTransform boundaryObject; // 이동 가능한 범위를 제한할 오브젝트
    private Vector2 boundarySize; // 이동 가능한 범위 크기

    private RectTransform rectTransform;
    private Canvas canvas;
    private bool isLocked = false; // 고정 여부
    //private float pressTime = 0f; // 버튼을 누르고 있는 시간을 저장하는 변수
    private PuzzleManager puzzleManager; // 퍼즐 매니저 참조

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        // boundaryObject의 크기를 사용하여 이동 범위 설정
        if (boundaryObject != null)
        {
            SetBoundarySize();
        }
    }

    void SetBoundarySize()
    {
        boundarySize = boundaryObject.rect.size / 2f;
    }

    public void SetPuzzleManager(PuzzleManager manager)
    {
        puzzleManager = manager;
    }

    public bool IsLocked()
    {
        return isLocked;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 대화 중일 때 드래그 시작 불가
        if (StartDialogue.IsDialoguePlaying || isLocked)
            return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 대화 중이거나 고정되었으면 드래그 불가
        if (StartDialogue.IsDialoguePlaying || isLocked)
            return;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            boundaryObject, eventData.position, eventData.pressEventCamera, out localPoint);

        float clampedX = Mathf.Clamp(localPoint.x, -boundarySize.x, boundarySize.x);
        float clampedY = Mathf.Clamp(localPoint.y, -boundarySize.y, boundarySize.y);

        rectTransform.anchoredPosition = new Vector2(clampedX, clampedY);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 대화 중이거나 고정되었으면 드래그 종료 처리 안 함
        if (StartDialogue.IsDialoguePlaying || isLocked)
            return;

        Vector3 targetPosition = targetObject.GetComponent<RectTransform>().position;
        Vector3 puzzlePosition = rectTransform.position;
        float distance = Vector2.Distance(puzzlePosition, targetPosition);

        if (distance <= 30f)
        {
            rectTransform.position = targetPosition;
            isLocked = true;
            locked = true;

            if (puzzleManager != null)
            {
                // puzzleManager.CheckPuzzleCompletion();
            }

            Debug.Log("고정");
        }
    }


    void Update()
    {
        if (isLocked && targetObject != null)
        {
            // 목표 오브젝트의 위치가 변경된 경우, 퍼즐 조각을 목표 오브젝트의 위치에 맞춥니다.
            Vector3 targetPosition = targetObject.GetComponent<RectTransform>().position;
            rectTransform.position = targetPosition;
        }
    }
}
