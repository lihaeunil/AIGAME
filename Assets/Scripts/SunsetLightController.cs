using UnityEngine;

public class SunsetLightController : MonoBehaviour
{
    public SpriteRenderer lightRenderer;

    [Header("노을 단계")]
    public Color stage1Color = new Color(1f, 0.45f, 0.25f, 0.06f);
    public Color stage2Color = new Color(1f, 0.32f, 0.18f, 0.09f);
    public Color stage3Color = new Color(0.65f, 0.28f, 0.75f, 0.12f);

    public void ChangeLight(int stage)
    {
        if (lightRenderer == null) return;

        if (stage == 1)
        {
            lightRenderer.color = stage1Color;
        }
        else if (stage == 2)
        {
            lightRenderer.color = stage2Color;
        }
        else if (stage == 3)
        {
            lightRenderer.color = stage3Color;
        }
    }
}