using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public float spawnInterval = 1f;  // 물체 생성 간격 (초)
    private float spawnTimer = 0f;  // 타이머
    private int goodCount = 1;  // Good 물체 생성 개수
    private int badCount = 1;   // Bad 물체 생성 개수
    private float timeElapsed = 0f;  // 게임이 진행된 시간 (물체가 증가하도록 조정)
    int maxBadCount = 3;
    void Update()
    {
        if (StartDialogue.IsDialoguePlaying)
            return;
        spawnTimer += Time.deltaTime;
        timeElapsed += Time.deltaTime;

        // ObjectPool이 null인지 확인
        if (ObjectPool.instance == null)
        {
            Debug.LogError("ObjectPool.instance is null! Please check if the ObjectPool script is assigned to a GameObject in the scene.");
            return;
        }

        // 물체 생성 간격이 줄어들도록 하기
        if (timeElapsed > 30f)
        {
            spawnInterval = 0.9f;
        }
        else if (timeElapsed > 60f)
        {
            spawnInterval = 0.8f;
        }

        // 물체가 생성될 시간에 도달하면 생성
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;

            // 물체의 양을 점차적으로 증가시킴
            goodCount = Mathf.FloorToInt(timeElapsed / 10f) + 1;
            badCount = Mathf.Min(Mathf.FloorToInt(timeElapsed / 15f) + 1, maxBadCount);

            // Good 타입 물체 생성 (goodCount만큼 생성)
            for (int i = 0; i < goodCount; i++)
            {
                // 물체 인덱스는 0, 1, 2 (Good 물체)
                GameObject goodObject = ObjectPool.instance.GetObject(Random.Range(0, 2));
                goodObject.transform.position = new Vector2(Random.Range(-8f, 8f), Random.Range(4f, 6f));  // 무작위 위치
            }

            // Bad 타입 물체 생성 (badCount만큼 생성)
            for (int i = 0; i < badCount; i++)
            {
                // 물체 인덱스는 3 (Bad 물체)
                GameObject badObject = ObjectPool.instance.GetObject(2);
                badObject.transform.position = new Vector2(Random.Range(-8f, 8f), Random.Range(4f, 6f));  // 무작위 위치
            }
        }
    }

}
