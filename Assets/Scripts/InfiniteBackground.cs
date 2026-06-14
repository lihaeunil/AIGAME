using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    // 내 바로 앞에 배치될 배경 (나의 목표 지점)
    public Transform frontBackground; 
    private float width;

    void Start()
    {
        if (GetComponent<SpriteRenderer>() != null)
        {
            width = GetComponent<SpriteRenderer>().bounds.size.x;
        }
    }

    void Update()
    {
        // 카메라가 나를 거의 다 지나갔을 때 (배경 길이만큼 차이날 때)
        if (Camera.main.transform.position.x > transform.position.x + width)
        {
            // [중요] 내 위치를 "앞 배경의 오른쪽 끝"으로 딱 붙입니다.
            // 0.05f를 빼주면 미세하게 겹쳐서 틈새가 절대 안 생깁니다!
            float newX = frontBackground.position.x + width - 0.05f;
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }
}