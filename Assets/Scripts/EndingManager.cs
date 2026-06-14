using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;
    [Header("엔딩 UI")]
    public GameObject endingPanel;
    public Transform playerTransform;
    [Header("설정")]
    public float moveTocenterDuration = 1f;
    public float waitAtCenter = 1.5f;
    public float moveOffScreenDuration = 1.5f;
    public float exitX = 15f;
    void Awake()
    {
        Instance = this;
    }
    public void StartEnding()
    {
        StartCoroutine(EndingSequence());
    }
    IEnumerator EndingSequence()
    {
        // 1. 엔딩 BGM
        AudioManager.Instance.PlayBGM(AudioManager.Instance.endingBGM);
        // 2. 엔딩 이미지 등장
        if (endingPanel != null)
            endingPanel.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        // 3. 캐릭터 중앙으로 이동
        yield return StartCoroutine(MoveToCenter());
        // 4. 중앙에서 대기
        yield return new WaitForSeconds(waitAtCenter);
        // 5. 캐릭터 오른쪽으로 퇴장
        yield return StartCoroutine(MoveOffScreen());
        // 6. 게임씬 재시작
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    IEnumerator MoveToCenter()
    {
        if (playerTransform == null) yield break;
        Vector3 startPos = playerTransform.position;
        Vector3 centerPos = new Vector3(0f, 0f, playerTransform.position.z);
        float time = 0f;
        while (time < moveTocenterDuration)
        {
            time += Time.deltaTime;
            float t = time / moveTocenterDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            playerTransform.position = Vector3.Lerp(startPos, centerPos, t);
            yield return null;
        }
        playerTransform.position = centerPos;
    }
    IEnumerator MoveOffScreen()
    {
        if (playerTransform == null) yield break;
        Vector3 startPos = playerTransform.position;
        Vector3 targetPos = new Vector3(exitX, playerTransform.position.y, playerTransform.position.z);
        float time = 0f;
        while (time < moveOffScreenDuration)
        {
            time += Time.deltaTime;
            float t = time / moveOffScreenDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            playerTransform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
    }
}