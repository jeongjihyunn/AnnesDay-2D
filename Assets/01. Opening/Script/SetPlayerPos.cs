using UnityEngine;

public class SetPlayerPos : MonoBehaviour
{
    void Start()
    {
        transform.position = PlayerPosData.pos;
        Debug.Log("플레이어 위치 설정됨: " + PlayerPosData.pos);
    }
}
