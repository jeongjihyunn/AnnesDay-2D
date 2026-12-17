using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환을 위한 네임스페이스 추가

public class FlowerManager : MonoBehaviour
{
    public static FlowerManager instance;
    public int score = 0;

    public bool Clear = false;  // 인스펙터에서 체크할 수 있는 성공 여부 변수 (디폴트 false)

    void Awake()
    {
        if (instance == null)
        {
            instance = this;  // 싱글톤 패턴
        }
    }

    void Update()
    {
        if (StartDialogue.IsDialoguePlaying)
            return;
        // 점수가 15가 되면 게임 성공으로 간주
        if (score >= 15 || Clear) // 점수가 15 이상이거나 Clear 체크박스가 true일 경우
        {
            Debug.Log("게임 성공!");

            // Stage3 클리어 상태를 true로 설정
            DataController.Instance.gameData.Stage3Clear = true;
            DataController.Instance.SaveGameData(); // 게임 데이터 저장

            // 위치 설정
            StageClearController stageClearController = FindObjectOfType<StageClearController>();
            if (stageClearController != null)
            {
                stageClearController.UpdateStageClear();
            }

            SceneManager.LoadScene("Opening");  // 오프닝 씬으로 전환
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);  // 점수 출력
    }

    public void DecreaseScore(int amount)
    {
        score -= amount;
        Debug.Log("Score: " + score);  // 점수 출력
    }
}
