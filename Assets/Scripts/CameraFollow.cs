using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // 한교동
    public float smoothing = 3f;   // 카메라 추격 속도 (높을수록 빠름)
    public float offsetZ = -10f;
    
    // 75% 지점에 도달했는지 체크할 기준선
    private float followThreshold = 0.75f; 
    private bool isFollowing = false;

    void LateUpdate()
    {
        if (target == null) return;

        // 1. 한교동의 현재 화면 위치 파악 (0~1)
        Vector3 screenPos = Camera.main.WorldToViewportPoint(target.position);

        // 2. 75% 지점을 넘으면 추격 모드 ON
        if (screenPos.x > followThreshold)
        {
            isFollowing = true;
        }

        // 3. 추격 모드일 때 작동
        if (isFollowing)
        {
            // 카메라가 가야 할 목표 위치 (한교동을 중앙(0.5)에 두는 위치가 아닌, 
            // 현재 한교동 위치에 맞춰 카메라를 부드럽게 이동)
            Vector3 targetPosition = new Vector3(target.position.x, transform.position.y, offsetZ);
            
            // Lerp를 사용하여 현재 위치에서 목표 위치까지 부드럽게 이동
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothing * Time.deltaTime);

            // 카메라가 한교동을 거의 중앙(0.52 정도)까지 데려왔다면 추격 모드 잠시 OFF
            if (screenPos.x <= 0.52f)
            {
                isFollowing = false;
            }
        }
    }
}