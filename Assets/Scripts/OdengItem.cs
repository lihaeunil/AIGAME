using UnityEngine;
using System.Collections;
public class OdengItem : MonoBehaviour
{
    [Header("점수")]
    public int scoreValue = 10;
    [Header("오뎅 생성 설정")]
    public float spacingMultiplier = 1.25f;
    public float sideMargin = 0.4f;
    [Header("먹히는 애니메이션")]
    public float collectDuration = 0.15f;
    public Vector3 targetOffset = new Vector3(0f, 0.3f, 0f);
    private bool isCollected = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (other.CompareTag("Player"))
        {
            isCollected = true;
            StartCoroutine(CollectAnimation(other.transform));
        }
    }
    private IEnumerator CollectAnimation(Transform player)
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
        Vector3 startPosition = transform.position;
        Vector3 startScale = transform.localScale;
        float time = 0f;
        while (time < collectDuration)
        {
            time += Time.deltaTime;
            float t = time / collectDuration;
            t = t * t;
            Vector3 targetPosition = player.position + targetOffset;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }
        if (GameManager.Instance != null)
        {
            AudioManager.Instance.PlayItemSFX(); // 👈 추가
            GameManager.Instance.AddScore(scoreValue);
        }
        Destroy(gameObject);
    }
    public void SpawnOnStartPlatform(
        GameObject odengPrefab,
        float startOdengX,
        float startOdengY,
        float startOdengWidth,
        Vector3 startOdengScale,
        float platformRightX
    )
    {
        if (odengPrefab == null) return;
        float spacing = startOdengWidth * spacingMultiplier;
        float startX = startOdengX + spacing;
        float endX = platformRightX - sideMargin;
        float y = startOdengY;
        SpawnLine(odengPrefab, startX, endX, y, spacing, startOdengScale);
    }
    public void SpawnOnGeneratedPlatform(
        GameObject odengPrefab,
        float platformCenterX,
        float platformY,
        float platformLength,
        float yOffsetFromPlatform,
        float startOdengWidth,
        Vector3 startOdengScale
    )
    {
        if (odengPrefab == null) return;
        float spacing = startOdengWidth * spacingMultiplier;
        float leftX = platformCenterX - platformLength / 2f + sideMargin;
        float rightX = platformCenterX + platformLength / 2f - sideMargin;
        float y = platformY + yOffsetFromPlatform;
        SpawnLine(odengPrefab, leftX, rightX, y, spacing, startOdengScale);
    }
    private void SpawnLine(
        GameObject odengPrefab,
        float startX,
        float endX,
        float y,
        float spacing,
        Vector3 scale
    )
    {
        if (endX <= startX) return;
        for (float x = startX; x <= endX; x += spacing)
        {
            GameObject newOdeng = Instantiate(
                odengPrefab,
                new Vector3(x, y, 0f),
                Quaternion.identity
            );
            newOdeng.transform.localScale = scale;
        }
    }
}