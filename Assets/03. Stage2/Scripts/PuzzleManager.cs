using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public List<PuzzlePiece> puzzles; // 퍼즐 조각들의 리스트
    public bool Clear = false;  // 인스펙터에서 체크할 수 있는 성공 여부 변수 (디폴트 false)

    void Start()
    {
        foreach (var puzzle in puzzles)
        {
            puzzle.SetPuzzleManager(this); // 각 퍼즐 조각에 PuzzleManager를 설정
        }
    }

    void Update()
    {
        // 게임이 클리어된 조건: 퍼즐 완료 또는 Clear 체크박스 true일 때
        if (Clear || IsPuzzleCompleted())
        {
            Debug.Log("게임 성공!");

            // Stage 2 클리어 상태를 업데이트
            DataController.Instance.gameData.Stage2Clear = true;  // Stage2 클리어 설정
            DataController.Instance.SaveGameData(); // 게임 데이터 저장

            StageClearController stageClearController = FindObjectOfType<StageClearController>();
            if (stageClearController != null)
            {
                stageClearController.UpdateStageClear(); // 여기가 핵심!
            }

            SceneManager.LoadScene("Opening");  // 오프닝 씬으로 전환
        }
    }

    // 퍼즐이 완료되었는지 확인하는 함수
    private bool IsPuzzleCompleted()
    {
        foreach (var puzzle in puzzles)
        {
            if (!puzzle.IsLocked()) // 퍼즐 조각이 고정되지 않은 경우
            {
                return false; // 하나라도 고정되지 않으면 false 반환
            }
        }
        return true; // 모든 퍼즐이 고정되었으면 true 반환
    }
}
