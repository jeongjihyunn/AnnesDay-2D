using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private AudioSource audioSource;

    public AudioClip titleClip;
    public AudioClip stage1Clip;
    public AudioClip stage2Clip;
    public AudioClip stage3Clip;
    public AudioClip stage4Clip;
    public AudioClip successendingClip;
    public AudioClip failendingClip;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.playOnAwake = false;

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string name = scene.name;

        switch (name)
        {
            case "Opening":
            case "Start":
                ChangeBGM(titleClip);
                break;
            case "Stage1":
                ChangeBGM(stage1Clip);
                break;
            case "Stage2":
                ChangeBGM(stage2Clip);
                break;
            case "Stage3":
                ChangeBGM(stage3Clip);
                break;
            case "Stage4":
                ChangeBGM(stage4Clip);
                break;
            case "SuccessEnding":
                ChangeBGM(successendingClip);
                break;
            case "FailEnding":
                ChangeBGM(failendingClip);
                break;
            default:
                StopBGM(); // À½¾Ç ¾ø´Â ¾À
                break;
        }
    }

    public void ChangeBGM(AudioClip newClip)
    {
        if (audioSource.clip == newClip) return;

        audioSource.clip = newClip;
        audioSource.Play();
    }

    public void StopBGM()
    {
        audioSource.Stop();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
