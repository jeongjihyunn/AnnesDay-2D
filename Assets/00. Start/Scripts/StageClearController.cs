using UnityEngine;
using UnityEngine.SceneManagement;

public class StageClearController : MonoBehaviour
{
    public string NowStgScene;
    public string NextStgScene;

    public Vector3 stage1Position = new Vector3(-1f, -2f, 0); // 스테이지 1의 위치
    public Vector3 stage2Position = new Vector3(3f, -2f, 0);  // 스테이지 2 위치
    public Vector3 stage3Position = new Vector3(7f, -2f, 0); // 스테이지 3 위치

    DataController datacontroller;
    private LineManager lineManager;

    private void Start()
    {
        datacontroller = DataController.Instance;
        lineManager = FindObjectOfType<LineManager>(); // 씬에서 LineManager 찾기
    }

    public void ClearStage()
    {
        // LineManager의 Clear 상태가 true이면 스테이지 클리어
        if (lineManager.Clear)
        {
            Debug.Log($"퍼즐 상태: Stage1Clear={datacontroller.gameData.Stage1Clear}, Stage2Clear={datacontroller.gameData.Stage2Clear}, Stage3Clear={datacontroller.gameData.Stage3Clear}");

            // 모든 퍼즐 클리어 확인
            if (datacontroller.gameData.Stage1Clear &&
                datacontroller.gameData.Stage2Clear &&
                datacontroller.gameData.Stage3Clear)
            {
                Debug.Log("모든 퍼즐 완료 확인됨. 다음 스테이지로 이동.");

                // 각 스테이지의 클리어 후 플레이어 위치 설정
                switch (datacontroller.gameData.nowStg)
                {
                    case 1:
                        PlayerPosData.pos = stage1Position; // 스테이지 1의 위치 설정
                        break;
                    case 2:
                        PlayerPosData.pos = stage2Position; // 스테이지 2의 위치 설정
                        break;
                    case 3:
                        PlayerPosData.pos = stage3Position; // 스테이지 3의 위치 설정
                        break;
                    default:
                        PlayerPosData.pos = stage1Position; // 기본 위치 설정
                        break;
                }
                datacontroller.gameData.nowStg++;

                PlayerPosData.romInx = 0;

                // 씬로드 (NextStgScene)
                Debug.Log("다음 스테이지로 돌아갑니다. (" + NextStgScene + ")");

                // 게임 데이터를 업데이트하고 저장
                SaveStageData();

                // 퍼즐 클리어 여부 되돌리기
                datacontroller.gameData.Stage1Clear = false;
                datacontroller.gameData.Stage2Clear = false;
                datacontroller.gameData.Stage3Clear = false;
            }
            else
            {
                Debug.Log("퍼즐 완료되지 않음, 기존 스테이지로 돌아갑니다. (" + NowStgScene + ")");
            }
        }
    }

    // 게임 데이터 저장 함수
    private void SaveStageData()
    {
        // 현재 클리어된 스테이지 상태를 저장
        datacontroller.gameData.Stage1Clear = true; // 예시: Stage 1 클리어
        datacontroller.SaveGameData(); // 데이터 저장
    }

    // `LineManager`에서 클리어 상태를 업데이트할 메서드
    public void UpdateStageClear()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        switch (currentScene)
        {
            case "Stage1":
                if (!datacontroller.gameData.Stage1Clear)
                {
                    Debug.Log("Stage1 클리어되지 않아 위치 저장 안됨");
                    return;
                }
                PlayerPosData.pos = stage1Position;
                break;

            case "Stage2":
                if (!datacontroller.gameData.Stage2Clear)
                {
                    Debug.Log("Stage2 클리어되지 않아 위치 저장 안됨");
                    return;
                }
                PlayerPosData.pos = stage2Position;
                break;

            case "Stage3":
                if (!datacontroller.gameData.Stage3Clear)
                {
                    Debug.Log("Stage3 클리어되지 않아 위치 저장 안됨");
                    return;
                }
                PlayerPosData.pos = stage3Position;
                break;
        }

        PlayerPosData.romInx = 0;
        datacontroller.SaveGameData();

        Debug.Log($"[{currentScene}] 위치 저장 완료: {PlayerPosData.pos}");
    }
}