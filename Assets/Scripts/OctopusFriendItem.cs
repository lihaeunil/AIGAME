using UnityEngine;
public class OctopusFriendItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlayItemSFX(); // 👈 추가
            GameManager.Instance.AddHeart();
            Destroy(gameObject);
        }
    }
}