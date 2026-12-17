using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool instance;

    public GameObject[] objectPrefabs;  // 여러 종류의 프리팹을 담을 배열
    public int poolSize = 10;  // 풀의 크기

    private List<Queue<GameObject>> objectPools = new List<Queue<GameObject>>();  // 각 프리팹에 대한 물체 풀

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        // objectPrefabs가 비어있는지 확인
        if (objectPrefabs.Length == 0)
        {
            Debug.LogError("ObjectPrefabs array is empty! Please assign prefabs in the inspector.");
        }

        // 각 프리팹에 대해 물체 풀 초기화
        for (int i = 0; i < objectPrefabs.Length; i++)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();
            for (int j = 0; j < poolSize; j++)
            {
                GameObject obj = Instantiate(objectPrefabs[i]);
                obj.SetActive(false);  // 초기에는 비활성화
                objectPool.Enqueue(obj);
            }
            objectPools.Add(objectPool);
        }
    }

    // 풀에서 특정 프리팹의 물체를 가져오기
    public GameObject GetObject(int prefabIndex)
    {
        if (prefabIndex >= 0 && prefabIndex < objectPools.Count)
        {
            Queue<GameObject> objectPool = objectPools[prefabIndex];
            if (objectPool.Count > 0)
            {
                GameObject obj = objectPool.Dequeue();
                obj.SetActive(true);
                return obj;
            }
            else
            {
                // 풀에 여유가 없으면 새로 생성
                GameObject obj = Instantiate(objectPrefabs[prefabIndex]);
                return obj;
            }
        }
        return null;
    }

    // 사용 후 오브젝트를 풀로 반환하기
    public void ReturnObject(int prefabIndex, GameObject obj)
    {
        if (prefabIndex >= 0 && prefabIndex < objectPools.Count)
        {
            obj.SetActive(false);
            objectPools[prefabIndex].Enqueue(obj);
        }
    }
}
