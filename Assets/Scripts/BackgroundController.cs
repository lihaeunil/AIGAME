using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    [Header("색이 바뀔 배경들")]
    public SpriteRenderer[] backgroundRenderers;

    [Header("노을 색감")]
    public Color colorAt200;
    public Color colorAt400;
    public Color colorAt600;

    public void ChangeColorByStage(int stage)
    {
        Color targetColor = Color.white;

        if (stage == 1)
            targetColor = colorAt200;
        else if (stage == 2)
            targetColor = colorAt400;
        else if (stage == 3)
            targetColor = colorAt600;

        foreach (SpriteRenderer renderer in backgroundRenderers)
        {
            if (renderer != null)
                renderer.color = targetColor;
        }
    }
}