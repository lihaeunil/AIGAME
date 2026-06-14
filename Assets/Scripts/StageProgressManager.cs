using UnityEngine;
public class StageProgressManager : MonoBehaviour
{
    public BackgroundController backgroundController;
    private HanGyodonMove player;
    private bool reached100;
    private bool reached200;
    private bool reached300;
    private bool reached400;
    private bool reached500;
    private bool reached600;
    private bool reached800;

    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<HanGyodonMove>();
    }

    public void CheckScore(int score)
    {
        if (score >= 100 && !reached100)
        {
            reached100 = true;
            Debug.Log("100점 도달");
            AudioManager.Instance.SetPlayBGMByStage(1);
        }
        if (score >= 200 && !reached200)
        {
            reached200 = true;
            Debug.Log("200점 도달 - 배경 색 1단계");
            backgroundController.ChangeColorByStage(1);
            AudioManager.Instance.SetPlayBGMByStage(2);
            player.SetSpeed(8f, 13f); // 👈 속도 증가
        }
        if (score >= 300 && !reached300)
        {
            reached300 = true;
            Debug.Log("300점 도달");
        }
        if (score >= 400 && !reached400)
        {
            reached400 = true;
            Debug.Log("400점 도달 - 배경 색 2단계");
            backgroundController.ChangeColorByStage(2);
            AudioManager.Instance.SetPlayBGMByStage(3);
            player.SetSpeed(11f, 16f); // 👈 속도 증가
        }
        if (score >= 500 && !reached500)
        {
            reached500 = true;
            Debug.Log("500점 도달");
        }
        if (score >= 600 && !reached600)
        {
            reached600 = true;
            Debug.Log("600점 도달 - 배경 색 3단계");
            backgroundController.ChangeColorByStage(3);
            AudioManager.Instance.SetPlayBGMByStage(4);
            player.SetSpeed(14f, 19f); // 👈 속도 증가
        }
        if (score >= 800 && !reached800)
        {
            reached800 = true;
            Debug.Log("800점 도달 - 엔딩");
            GameManager.Instance.TriggerEnding();
        }
    }
}