using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject[] hearts;
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    [Header("시작 / 튜토리얼 패널")]
    public GameObject startPanel;
    public GameObject tutorialPanel;
    public StageProgressManager stageProgressManager;
    public bool IsGameRunning = true;
    private int hp = 3;
    public int score = 0;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(false);
        hp = hearts.Length;
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(true);
        }
        scoreText.text = "Score: " + score;
        if (startPanel != null)
            startPanel.SetActive(true);
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
        AudioManager.Instance.PlayBGM(AudioManager.Instance.readyBGM);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            LoseHeart();
        }
    }
    public void OpenTutorial()
    {
        if (startPanel != null)
            startPanel.SetActive(false);
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
            StartCoroutine(OpenPanelAnimation(tutorialPanel));
        }
    }
    public void StartGame()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioManager.Instance.SetPlayBGMByStage(1);
    }
    IEnumerator OpenPanelAnimation(GameObject panel)
    {
        RectTransform rect = panel.GetComponent<RectTransform>();
        if (rect == null)
            yield break;
        rect.localScale = Vector3.zero;
        float time = 0f;
        float duration = 0.25f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / duration;
            rect.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
            yield return null;
        }
        rect.localScale = Vector3.one;
    }
    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
        if (stageProgressManager != null)
        {
            stageProgressManager.CheckScore(score);
        }
    }
    public void LoseHeart()
    {
        if (!IsGameRunning) return;
        hp--;
        if (hp >= 0 && hp < hearts.Length)
        {
            hearts[hp].SetActive(false);
        }
        if (hp <= 0)
        {
            GameOver();
        }
    }
    public void TakeDamage()
    {
        LoseHeart();
    }
    public void AddHeart()
    {
        if (!IsGameRunning) return;
        if (hp >= hearts.Length) return;
        hearts[hp].SetActive(true);
        hp++;
    }
    public void GameOver()
    {
        IsGameRunning = false;
        gameOverPanel.SetActive(true);
        AudioManager.Instance.PlayBGM(AudioManager.Instance.endingBGM);
        Debug.Log("Game Over!");
    }
    public void TriggerEnding() // 👈 추가
    {
        IsGameRunning = false;
        Time.timeScale = 1f;
        EndingManager.Instance.StartEnding();
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}