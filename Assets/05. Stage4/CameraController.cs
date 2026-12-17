using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;         // 따라갈 대상 (플레이어)
    public float smoothSpeed = 0.125f;
    public float fixedY = 0f;        // 고정된 Y 좌표

    public float minX = -10f;        // 카메라 최소 X
    public float maxX = 10f;         // 카메라 최대 X

    void LateUpdate()
    {
        if (target == null) return;

        // 따라가고자 하는 위치
        Vector3 desiredPosition = new Vector3(target.position.x, fixedY, transform.position.z);

        // 부드럽게 이동
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // X 범위 제한
        float clampedX = Mathf.Clamp(smoothedPosition.x, minX, maxX);

        // 최종 위치 적용
        transform.position = new Vector3(clampedX, fixedY, smoothedPosition.z);
    }
}
