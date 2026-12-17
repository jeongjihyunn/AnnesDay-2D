using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class FadeManager : MonoBehaviour
{
    public static FadeManager instance;
    public CanvasGroup fadeCanvasGroup;  // 페이드 효과를 적용할 CanvasGroup
    float fadeDuration = 1f;
    PlayerController playerController;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (fadeCanvasGroup != null)
        {
            // 페이드 캔버스를 씬 전환 시 유지
            DontDestroyOnLoad(fadeCanvasGroup.gameObject);
        }
        else
        {
            Debug.LogError("FadeCanvasGroup이 설정되지 않았습니다.");
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerController = FindObjectOfType<PlayerController>();

        if (fadeCanvasGroup != null)
        {
            // 씬이 로드된 후 페이드 아웃 실행
            StartCoroutine(FadeOut());
            Debug.Log($"씬 시작할때 로드되는 페이드: {scene.name}");
        }
    }

    private void SetPlayerControl(bool enabled)
    {
        if (playerController != null)
        {
           // playerController.SetMove(enabled);
        }
    }

    // 씬 이름으로 씬 전환
    public void ChangeScene(string sceneName)
    {
        StartCoroutine(FadeAndLoadScene(sceneName));  // 씬 전환과 페이드 효과 실행
    }

    private IEnumerator FadeAndLoadScene(string sceneName)
    {
        yield return StartCoroutine(FadeIn());  // 페이드 인
        SceneManager.LoadScene(sceneName);  // 씬 로딩
    }

    private IEnumerator FadeIn()
    {
        yield return StartCoroutine(FadeIn(fadeDuration));
    }

    private IEnumerator FadeIn(float duration)
    {
        SetPlayerControl(false);  // 플레이어의 입력을 차단
        float time = 0f;
        fadeCanvasGroup.alpha = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Clamp01(time / duration);
            yield return null;
        }
        fadeCanvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        SetPlayerControl(false);  // 플레이어의 입력을 차단
        float time = 0f;
        fadeCanvasGroup.alpha = 1f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            fadeCanvasGroup.alpha = 1f - Mathf.Clamp01(time / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = 0f;

        SetPlayerControl(true);  // 플레이어의 입력을 복원
    }
}
