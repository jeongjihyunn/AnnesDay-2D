using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LineManager : MonoBehaviour
{
    public GameObject linePrefab;
    public bool Clear = false;  // 인스펙터에서 체크할 수 있는 성공 여부 변수 (디폴트 false)
   
    private LineRenderer currentLineRenderer;
    private List<LineRenderer> lineRenderers = new List<LineRenderer>();
    private HashSet<(Vector3, Vector3)> connectedPairs = new HashSet<(Vector3, Vector3)>();
    private bool isDrawing = false;
    private GameObject lastConnectedObject = null;
    private const int maxConnections = 40;


    void Update()
    {
        if (isDrawing && currentLineRenderer != null)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(
                Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane));
            currentLineRenderer.SetPosition(1, new Vector3(mousePosition.x, mousePosition.y, 0));
        }

        // 선 연결 완료 또는 체크박스가 true일 때 게임 성공 처리
        if ((connectedPairs.Count / 2 == maxConnections) || Clear)
        {
            Debug.Log("Game Complete!");
            Clear = true;
            SceneManager.LoadScene("Opening");  // 성공 후 오프닝 씬으로 전환

            // Stage1Clear 상태를 true로 설정하고 저장
            DataController.Instance.gameData.Stage1Clear = true;  // 예시: Stage 1 클리어
            DataController.Instance.SaveGameData();

            // StageClearController에 클리어 상태 전달 (필요한 경우)
            StageClearController stageClearController = FindObjectOfType<StageClearController>();
            if (stageClearController != null)
            {
                stageClearController.UpdateStageClear();
            }
        }
    }

    public void StartNewLine(Vector3 startPos)
    {
        GameObject lineObject = Instantiate(linePrefab);
        currentLineRenderer = lineObject.GetComponent<LineRenderer>();
        currentLineRenderer.startWidth = 0.1f;
        currentLineRenderer.endWidth = 0.1f;
        currentLineRenderer.SetPosition(0, startPos);
        currentLineRenderer.SetPosition(1, startPos);
        lineRenderers.Add(currentLineRenderer);
        isDrawing = true;
    }

    public void EndCurrentLine(Vector3 endPos, GameObject connectedObject)
    {
        if (currentLineRenderer != null)
        {
            if (connectedObject != null && !IsConnected(currentLineRenderer.GetPosition(0), endPos))
            {
                currentLineRenderer.SetPosition(1, endPos);
                connectedPairs.Add((currentLineRenderer.GetPosition(0), endPos));
                connectedPairs.Add((endPos, currentLineRenderer.GetPosition(0))); // Bidirectional connection

                lastConnectedObject = connectedObject;
            }
            else
            {
                Destroy(currentLineRenderer.gameObject); // 이미 연결되어있다면 지워짐
            }

            currentLineRenderer = null;
            isDrawing = false;
        }
    }

    public bool IsConnected(Vector3 start, Vector3 end)
    {
        return connectedPairs.Contains((start, end));
    }

    public bool CanSelect(GameObject obj)
    {
        return lastConnectedObject == null || lastConnectedObject == obj;
    }
}
