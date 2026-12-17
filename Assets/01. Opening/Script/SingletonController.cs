using System.Collections.Generic;
using UnityEngine;

public class SingletonController : MonoBehaviour
{
    public static SingletonController instance;

    public HashSet<string> clearedStages = new HashSet<string>(); // 클리어한 스테이지 목록

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void MarkStageAsCleared(string stageName)
    {
        if (!clearedStages.Contains(stageName))
        {
            clearedStages.Add(stageName);
            Debug.Log(stageName + " 클리어됨!");
        }
    }

    public bool IsStageCleared(string stageName)
    {
        return clearedStages.Contains(stageName);
    }
}
