using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float fallSpeed = 5f;  // 떨어지는 속도
    public enum ObjectType { Good, Bad }  // 물체의 종류
    public ObjectType objectType;
    private float lifetime = 5f;  // 물체가 화면에 나타난 후 자동으로 파괴될 시간 (초)

    void Start()
    {
        // 물체가 일정 시간 후 자동으로 파괴되도록 타이머 설정
        Invoke("DestroyObject", lifetime);
    }

    void Update()
    {
        // 물체가 떨어지도록 설정
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Flower"))
        {
            // 플레이어와 충돌 시 점수 처리
            if (objectType == ObjectType.Good)
            {
                FlowerManager.instance.AddScore(1);  // 점수 증가
            }
            else if (objectType == ObjectType.Bad)
            {
                FlowerManager.instance.DecreaseScore(1);  // 점수 감소
            }

            // 물체가 플레이어와 충돌하면 풀로 반환 (타입에 따라 인덱스 변경)
            int objectIndex = (objectType == ObjectType.Good) ? 0 : 1;
            ObjectPool.instance.ReturnObject(objectIndex, gameObject);
        }
    }

    // 일정 시간 후 물체가 자동으로 파괴됨
    void DestroyObject()
    {
        // 물체가 자동으로 풀에 반환되도록 타입에 따라 인덱스 설정
        int objectIndex = (objectType == ObjectType.Good) ? 0 : 1;
        ObjectPool.instance.ReturnObject(objectIndex, gameObject);  // 풀로 반환
    }
}
