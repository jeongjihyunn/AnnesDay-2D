using UnityEngine;

public class Horse : MonoBehaviour
{
    private LineManager lineManager;
    private bool isDrawing = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        lineManager = FindObjectOfType<LineManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = true; // 처음에는 모두 보이도록 설정
    }

    private void OnMouseDown()
    {
        if (StartDialogue.IsDialoguePlaying)
            return;

        if (!lineManager.CanSelect(gameObject))
            return;

        isDrawing = true;
        lineManager.StartNewLine(transform.position);
    }

    private void OnMouseUp()
    {
        if (StartDialogue.IsDialoguePlaying)
            return;

        if (!isDrawing)
            return;

        isDrawing = false;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

        if (hit.collider != null && hit.collider.gameObject != gameObject)
        {
            if (IsPosConnection(gameObject, hit.collider.gameObject))
            {
                lineManager.EndCurrentLine(hit.collider.gameObject.transform.position, hit.collider.gameObject);
                Debug.Log(hit.collider.gameObject.name + "에 연결되었습니다!");
            }
            else
            {
                lineManager.EndCurrentLine(transform.position, null);
                Debug.Log("연결할 수 없습니다.");
            }
        }
        else
        {
            lineManager.EndCurrentLine(transform.position, null);
            Debug.Log("연결 실패");
        }
    }

    private bool IsPosConnection(GameObject obj1, GameObject obj2)
    {
        // obj1과 obj2가 가능한 연결 조합에 포함되어 있는지 확인
        return (obj1.name == "C1" || obj1.name == "C2") &&
               (obj2.name == "C1" || obj2.name == "C2") ||
               (obj1.name == "C2" || obj1.name == "C3") &&
               (obj2.name == "C2" || obj2.name == "C3") ||
               (obj1.name == "C3" || obj1.name == "C4") &&
               (obj2.name == "C3" || obj2.name == "C4") ||
               (obj1.name == "C4" || obj1.name == "C5") &&
               (obj2.name == "C4" || obj2.name == "C5") ||
               (obj1.name == "C5" || obj1.name == "C6") &&
               (obj2.name == "C5" || obj2.name == "C6") ||
               (obj1.name == "C6" || obj1.name == "C7") &&
               (obj2.name == "C6" || obj2.name == "C7") ||
               (obj1.name == "C7" || obj1.name == "C8") &&
               (obj2.name == "C7" || obj2.name == "C8") ||
               (obj1.name == "C8" || obj1.name == "C9") &&
               (obj2.name == "C8" || obj2.name == "C9") ||
               (obj1.name == "C9" || obj1.name == "C10") &&
               (obj2.name == "C9" || obj2.name == "C10") ||
               (obj1.name == "C10" || obj1.name == "C11") &&
               (obj2.name == "C10" || obj2.name == "C11") ||
               (obj1.name == "C11" || obj1.name == "C12") &&
               (obj2.name == "C11" || obj2.name == "C12") ||
               (obj1.name == "C12" || obj1.name == "C13") &&
               (obj2.name == "C12" || obj2.name == "C13") ||
               (obj1.name == "C13" || obj1.name == "C14") &&
               (obj2.name == "C13" || obj2.name == "C14") ||
               (obj1.name == "C14" || obj1.name == "C15") &&
               (obj2.name == "C14" || obj2.name == "C15") ||
               (obj1.name == "C15" || obj1.name == "C16") &&
               (obj2.name == "C15" || obj2.name == "C16") ||
               (obj1.name == "C16" || obj1.name == "C17") &&
               (obj2.name == "C16" || obj2.name == "C17") ||
               (obj1.name == "C17" || obj1.name == "C18") &&
               (obj2.name == "C17" || obj2.name == "C18") ||
               (obj1.name == "C18" || obj1.name == "C19") &&
               (obj2.name == "C18" || obj2.name == "C19") ||
               (obj1.name == "C19" || obj1.name == "C20") &&
               (obj2.name == "C19" || obj2.name == "C20") ||
               (obj1.name == "C20" || obj1.name == "C21") &&
               (obj2.name == "C20" || obj2.name == "C21") ||
               (obj1.name == "C21" || obj1.name == "C22") &&
               (obj2.name == "C21" || obj2.name == "C22") ||
               (obj1.name == "C22" || obj1.name == "C23") &&
               (obj2.name == "C22" || obj2.name == "C23") ||
               (obj1.name == "C23" || obj1.name == "C24") &&
               (obj2.name == "C23" || obj2.name == "C24") ||
               (obj1.name == "C24" || obj1.name == "C25") &&
               (obj2.name == "C24" || obj2.name == "C25") ||
               (obj1.name == "C25" || obj1.name == "C26") &&
               (obj2.name == "C25" || obj2.name == "C26") ||
               (obj1.name == "C26" || obj1.name == "C27") &&
               (obj2.name == "C26" || obj2.name == "C27") ||
               (obj1.name == "C27" || obj1.name == "C28") &&
               (obj2.name == "C27" || obj2.name == "C28") ||
               (obj1.name == "C28" || obj1.name == "C29") &&
               (obj2.name == "C28" || obj2.name == "C29") ||
               (obj1.name == "C29" || obj1.name == "C30") &&
               (obj2.name == "C29" || obj2.name == "C30") ||
               (obj1.name == "C30" || obj1.name == "C31") &&
               (obj2.name == "C30" || obj2.name == "C31") ||
               (obj1.name == "C31" || obj1.name == "C32") &&
               (obj2.name == "C31" || obj2.name == "C32") ||
               (obj1.name == "C32" || obj1.name == "C33") &&
               (obj2.name == "C32" || obj2.name == "C33") ||
               (obj1.name == "C33" || obj1.name == "C34") &&
               (obj2.name == "C33" || obj2.name == "C34") ||
               (obj1.name == "C34" || obj1.name == "C35") &&
               (obj2.name == "C34" || obj2.name == "C35") ||
               (obj1.name == "C35" || obj1.name == "C36") &&
               (obj2.name == "C35" || obj2.name == "C36") ||
               (obj1.name == "C36" || obj1.name == "C37") &&
               (obj2.name == "C36" || obj2.name == "C37") ||
               (obj1.name == "C37" || obj1.name == "C38") &&
               (obj2.name == "C37" || obj2.name == "C38") ||
               (obj1.name == "C38" || obj1.name == "C39") &&
               (obj2.name == "C38" || obj2.name == "C39") ||
               (obj1.name == "C39" || obj1.name == "C40") &&
               (obj2.name == "C39" || obj2.name == "C40") ||
               (obj1.name == "C40" || obj1.name == "C1") &&
               (obj2.name == "C40" || obj2.name == "C1");
    }

}
