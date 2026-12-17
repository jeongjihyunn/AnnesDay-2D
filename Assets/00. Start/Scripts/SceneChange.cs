using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // 버튼을 사용하려면 필요

public class SceneChange : MonoBehaviour
{
    // 버튼을 클릭하면 전환될 씬 이름
    public string sceneName;
    public string sceneToLoad;

    private Button button;

    void Start()
    {
        // 버튼 컴포넌트를 찾고 클릭 이벤트에 함수를 등록
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }
    }

    // 버튼 클릭 시 호출되는 함수
    void OnButtonClick()
    {
        if (sceneToLoad == "Stage4")
        {
            var data = DataController.Instance.gameData;
            data.Stage4DialoguePlayed = true; // 대사 스킵 플래그 설정
            DataController.Instance.SaveGameData();
        }
        // 씬 전환
        SceneManager.LoadScene(sceneName);
    }
}
